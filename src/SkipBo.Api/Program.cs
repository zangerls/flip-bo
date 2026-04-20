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
            p => new PlayerDto(
                p.Name,
                p.StockPile.CardsInPile,
                p.StockPile.CardsInPile == 0 ? null : p.StockPile.GetTopCard(),
                p.Hand.CardsInHand,
                p.DiscardPiles
                    .Select(dp => new DiscardPileDto(dp.CardsInPile == 0 ? null : dp.GetTopCard()))
                    .ToArray()
                )
        ).ToArray(),
        state.CurrentPlayerIndex,
        state.BuildPiles.Select(bp => new BuildPileDto(bp.CardsInPile == 0 ? null : bp.GetTopCard())).ToArray()
    );
})
.WithName("GetGameState");

app.Run();
