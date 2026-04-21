using Scalar.AspNetCore;
using SkipBo.Core;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<Game>(new Game(["Player 1", "Player 2"], 20));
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

app.MapGet("/state", (Game game) =>
{
    var state = game.GetGameState();

    return new GameStateDto(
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
    );
})
.WithName("GetGameState");

app.MapGet("/players/{index:int}", (int index, Game game) =>
{
    try
    {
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

app.MapPost("/players/{index:int}/play/stock", (int index, PlayFromStockDto body, Game game) =>
{
    try
    {
        game.PlayFromStock(index, body.BuildPileIndex);
        return Results.Ok();
    }
    catch (InvalidOperationException e)
    {
        return Results.BadRequest(e.Message);
    }
})
.WithName("PlayFromStock");

app.MapPost("/players/{index:int}/play/hand", (int index, PlayFromHandDto body, Game game) =>
{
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

app.MapPost("/players/{index:int}/play/discard", (int index, PlayFromDiscardDto body, Game game) =>
{
    try
    {
        game.PlayFromDiscard(index, body.DiscardPileIndex, body.BuildPileIndex);
        return Results.Ok();
    }
    catch (InvalidOperationException e)
    {
        return Results.BadRequest(e.Message);
    }
})
.WithName("PlayFromDiscard");

app.MapPost("/players/{index:int}/discard", (int index, DiscardDto body, Game game) =>
{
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

app.Run();
