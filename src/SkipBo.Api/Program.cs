using SkipBo.Core;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<Game>(new Game(["Player 1", "Player 2"], 20));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/state", (Game game) =>
{
    var state = game.GetGameState();

    return new GameStateDto(
        state.Players.Select(
            p => new GamePlayerDto(
                p.Name,
                p.StockPile.CardsInPile,
                p.StockPile.CardsInPile == 0 ? null : p.StockPile.GetTopCard(),
                p.Hand.CardsInHand,
                p.DiscardPiles
                    .Select(dp => new GameDiscardPileDto(dp.CardsInPile == 0 ? null : dp.GetTopCard()))
                    .ToArray()
                )
        ).ToArray(),
        state.CurrentPlayerIndex,
        state.BuildPiles.Select(bp => new GameBuildPileDto(bp.CardsInPile == 0 ? null : bp.GetTopCard())).ToArray()
    );
})
.WithName("GetGameState");

app.MapGet("/players/{index:int}", (int index, Game game) =>
{
    Player player = game.GetPlayerByIndex(index);

    return new PlayerStateDto(
        player.Name,
        player.StockPile.CardsInPile,
        player.StockPile.CardsInPile == 0 ? null : player.StockPile.GetTopCard(),
        player.DiscardPiles.Select(dp => new PlayerDiscardPileDto(dp.CardsInPile == 0 ? null : dp.GetTopCard(), dp.Cards.ToList())).ToArray(),
        new PlayerHandDto(player.Hand.Cards.ToList()),
        game.PlayerTurnIndex == index
    );

})
.WithName("GetPlayerByIndex");

app.Run();
