using System.Collections.Concurrent;
using Scalar.AspNetCore;
using SkipBo.Core;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<ConcurrentDictionary<Guid, Game>>(new ConcurrentDictionary<Guid, Game>());
builder.Services.AddCors(opts =>
{
    opts.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseCors();

app.MapGet("/games/{gameId:guid}/state", (Guid gameId, ConcurrentDictionary<Guid, Game> games) =>
{
    if (!games.TryGetValue(gameId, out var game))
    {
        return Results.NotFound("Game not found");
    }
    var state = game.GetGameState();

    if (game.WinnerIndex != null)
    {
        bool gameRemoved = games.Remove(gameId, out _);
        if (!gameRemoved)
        {
            Console.WriteLine("Could not find game");
        }
    }

    return Results.Ok(new GameStateDto(
        state.Players.Select(
            p => new GamePlayerDto(
                p.Name,
                p.StockPile.CardsInPile,
                p.StockPile.CardsInPile == 0 ? null : p.StockPile.GetTopCard().Value,
                p.Hand.CardsInHand,
                p.DiscardPiles
                    .Select(dp => new GameDiscardPileDto(dp.CardsInPile == 0 ? null : dp.GetTopCard().Value))
                    .ToArray()
                )
        ).ToArray(),
        state.CurrentPlayerIndex,
        state.BuildPiles.Select(bp => new GameBuildPileDto(bp.CardsInPile, bp.CardsInPile == 0 ? null : bp.GetTopCard().Value)).ToArray(),
        game.WinnerIndex
    ));
})
.WithName("GetGameState");

app.MapGet("games/{gameId:guid}/players/{index:int}", (Guid gameId, int index, ConcurrentDictionary<Guid, Game> games) =>
{
    try
    {
        if (!games.TryGetValue(gameId, out var game))
        {
            return Results.NotFound("Game not found");
        }
        Player player = game.GetPlayerByIndex(index);

        return Results.Ok(
            new PlayerStateDto(
                player.Name,
                player.StockPile.CardsInPile,
                player.StockPile.CardsInPile == 0 ? null : player.StockPile.GetTopCard().Value,
                player.DiscardPiles.Select(dp => new PlayerDiscardPileDto(dp.CardsInPile == 0 ? null : dp.GetTopCard().Value, dp.Cards.Select(c => c.Value).ToList())).ToArray(),
                new PlayerHandDto(player.Hand.Cards.Select(c => c.Value).ToList()),
                game.PlayerTurnIndex == index
            )
        );
    }
    catch (ArgumentOutOfRangeException e)
    {
        return Results.NotFound(e.Message);
    }
})
.WithName("GetPlayerByIndex");

app.MapPost("/games/{gameId:guid}/players/{index:int}/play/stock", (Guid gameId, int index, PlayFromStockDto body, ConcurrentDictionary<Guid, Game> games) =>
{
    try
    {
        if (!games.TryGetValue(gameId, out var game))
        {
            return Results.NotFound("Game not found");
        }
        game.PlayFromStock(index, body.BuildPileIndex);
        return Results.Ok();
    }
    catch (InvalidOperationException e)
    {
        return Results.BadRequest(e.Message);
    }
})
.WithName("PlayFromStock");

app.MapPost("/games/{gameId:guid}/players/{index:int}/play/hand", (Guid gameId, int index, PlayFromHandDto body, ConcurrentDictionary<Guid, Game> games) =>
{
    if (!games.TryGetValue(gameId, out var game))
    {
        return Results.NotFound("Game not found");
    }

    if (!Card.IsValidCard(body.CardValue)) return Results.BadRequest("Invalid card value");

    try
    {
        game.PlayFromHand(index, new Card(body.CardValue), body.BuildPileIndex);
        return Results.Ok();
    }
    catch (InvalidOperationException e)
    {
        return Results.BadRequest(e.Message);
    }
})
.WithName("PlayFromHand");

app.MapPost("/games/{gameId:guid}/players/{index:int}/play/discard", (Guid gameId, int index, PlayFromDiscardDto body, ConcurrentDictionary<Guid, Game> games) =>
{
    try
    {
        if (!games.TryGetValue(gameId, out var game))
        {
            return Results.NotFound("Game not found");
        }

        game.PlayFromDiscard(index, body.DiscardPileIndex, body.BuildPileIndex);
        return Results.Ok();
    }
    catch (InvalidOperationException e)
    {
        return Results.BadRequest(e.Message);
    }
})
.WithName("PlayFromDiscard");

app.MapPost("/games/{gameId:guid}/players/{index:int}/discard", (Guid gameId, int index, DiscardDto body, ConcurrentDictionary<Guid, Game> games) =>
{
    if (!games.TryGetValue(gameId, out var game))
    {
        return Results.NotFound("Game not found");
    }

    if (!Card.IsValidCard(body.CardValue)) return Results.BadRequest("Invalid card value");

    try
    {
        game.Discard(index, new Card(body.CardValue), body.DiscardPileIndex);
        return Results.Ok();
    }
    catch (InvalidOperationException e)
    {
        return Results.BadRequest(e.Message);
    }
})
.WithName("Discard");

app.MapPost("/games", (GameDto body, ConcurrentDictionary<Guid, Game> games) =>
{
    Guid id = Guid.NewGuid();
    games[id] = new Game(body.Names, body.StockPileSize);
    return Results.Ok(new { id });
})
.WithName("CreateGame");

app.Run();
