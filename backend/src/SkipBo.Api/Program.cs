using System.Collections.Concurrent;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.SignalR;
using Scalar.AspNetCore;
using SkipBo.Api;
using SkipBo.Api.Auth;
using SkipBo.Core;

const int MaxGames = 500;
const string CreateGamePolicy = "create-game";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDataProtection();
builder.Services.AddSignalR();
builder.Services.AddSingleton(new ConcurrentDictionary<Guid, GameRoom>());
builder.Services.AddSingleton(new ConcurrentDictionary<string, Guid>());
builder.Services.AddHostedService<GameCleanupService>();
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});
builder.Services.AddRateLimiter(opts =>
{
    opts.AddSlidingWindowLimiter(CreateGamePolicy, o =>
    {
        o.PermitLimit = 5;
        o.Window = TimeSpan.FromMinutes(1);
        o.SegmentsPerWindow = 3;
        o.QueueLimit = 0;
    });
    opts.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});
var allowedOrigin = builder.Configuration["Cors:AllowedOrigin"] ?? "http://localhost:3000";
builder.Services.AddCors(opts =>
{
    opts.AddDefaultPolicy(policy =>
    {
        policy
            .WithOrigins(allowedOrigin)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseForwardedHeaders();
app.UseHttpsRedirection();
app.UseWebSockets();
app.UseCors();
app.UseRateLimiter();
app.UseMiddleware<IdentityCookieMiddleware>();

app.MapHub<GameHub>("/hubs/game");

app.MapGet("/me", (HttpContext ctx) =>
{
    var user = ctx.GetCurrentUser();
    return Results.Ok(new { userId = user.Id, displayName = user.DisplayName });
})
.WithName("GetMe");

app.MapPut("/me/name", (SetNameDto body, HttpContext ctx) =>
{
    var trimmed = body.Name?.Trim() ?? "";
    if (trimmed.Length == 0 || trimmed.Length > 20)
        return Results.BadRequest(new { error = "InvalidName" });

    ctx.SetCurrentUserName(trimmed);
    return Results.Ok();
})
.WithName("SetName");

app.MapGet("/health", () => Results.Ok())
.WithName("Health");

app.MapPost("/games", (
    CreateGameDto body,
    HttpContext ctx,
    ConcurrentDictionary<Guid, GameRoom> rooms,
    ConcurrentDictionary<string, Guid> codeIndex) =>
{
    if (rooms.Count >= MaxGames)
        return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);

    if (body.PlayerCount < 2 || body.PlayerCount > 4)
        return Results.BadRequest(new { error = "InvalidPlayerCount" });

    var user = ctx.GetCurrentUser();
    Guid id = Guid.NewGuid();
    string code = JoinCodeGenerator.Generate(codeIndex);

    string[] placeholderNames = Enumerable.Range(0, body.PlayerCount)
        .Select(i => $"Seat {i + 1}")
        .ToArray();
    Game game = new Game(placeholderNames, body.StockPileSize);
    GameRoom room = new GameRoom(id, code, body.PlayerCount, game);

    var join = room.TryJoin(user);
    rooms[id] = room;
    codeIndex[code] = id;

    return Results.Ok(new CreateGameResponse(id, code, join.SeatIndex));
})
.WithName("CreateGame")
.RequireRateLimiting(CreateGamePolicy);

app.MapPost("/games/join", (
    JoinGameDto body,
    HttpContext ctx,
    ConcurrentDictionary<Guid, GameRoom> rooms,
    ConcurrentDictionary<string, Guid> codeIndex) =>
{
    string code = JoinCodeGenerator.Normalize(body.JoinCode);
    if (!codeIndex.TryGetValue(code, out Guid id) || !rooms.TryGetValue(id, out GameRoom? room))
        return Results.NotFound(new { error = "GameNotFound" });

    var user = ctx.GetCurrentUser();
    var result = room.TryJoin(user);
    if (result.Status == JoinStatus.Full)
        return Results.Conflict(new { error = "GameFull" });

    return Results.Ok(new JoinGameResponse(id, code, result.SeatIndex));
})
.WithName("JoinGame");

app.MapGet("/games/{gameId:guid}/state", (Guid gameId, HttpContext ctx, ConcurrentDictionary<Guid, GameRoom> rooms) =>
{
    if (!TryRequireSeat(gameId, ctx, rooms, out GameRoom? room, out _, out var error))
    {
        return error!;
    }
    return Results.Ok(BuildGameStateDto(room!.Game));
})
.WithName("GetGameState");

app.MapGet("/games/{gameId:guid}/me", (Guid gameId, HttpContext ctx, ConcurrentDictionary<Guid, GameRoom> rooms) =>
{
    if (!TryRequireSeat(gameId, ctx, rooms, out var room, out int seat, out var error))
    {
        return error!;
    }
    return Results.Ok(BuildPlayerStateDto(room!.Game, seat));
})
.WithName("GetMyPlayerState");

app.MapPost("/games/{gameId:guid}/play/stock",
    async (
        Guid gameId,
        PlayFromStockDto body,
        HttpContext ctx,
        ConcurrentDictionary<Guid, GameRoom> rooms,
        ConcurrentDictionary<string, Guid> codeIndex,
        IHubContext<GameHub> hub,
        ILogger<Program> logger
    ) =>
{
    if (!TryRequireSeat(gameId, ctx, rooms, out var room, out int seat, out var error)) return error!;
    try
    {
        room!.Game.PlayFromStock(seat, body.BuildPileIndex);
        await AfterMove(gameId, room, hub, rooms, codeIndex);
        return Results.Ok();
    }
    catch (InvalidOperationException ex)
    {
        logger.LogWarning(ex, "Invalid move (PlayFromStock) by seat {Seat} in game {GameId}", seat, gameId);
        return Results.BadRequest(new { error = "InvalidMove" });
    }
})
.WithName("PlayFromStock");

app.MapPost("/games/{gameId:guid}/play/hand",
    async (
        Guid gameId,
        PlayFromHandDto body,
        HttpContext ctx,
        ConcurrentDictionary<Guid, GameRoom> rooms,
        ConcurrentDictionary<string, Guid> codeIndex,
        IHubContext<GameHub> hub,
        ILogger<Program> logger
    ) =>
{
    if (!TryRequireSeat(gameId, ctx, rooms, out var room, out int seat, out var error)) return error!;
    if (!Card.IsValidCard(body.CardValue)) return Results.BadRequest(new { error = "InvalidCard" });
    try
    {
        room!.Game.PlayFromHand(seat, new Card(body.CardValue), body.BuildPileIndex);
        await AfterMove(gameId, room, hub, rooms, codeIndex);
        return Results.Ok();
    }
    catch (InvalidOperationException ex)
    {
        logger.LogWarning(ex, "Invalid move (PlayFromHand) by seat {Seat} in game {GameId}", seat, gameId);
        return Results.BadRequest(new { error = "InvalidMove" });
    }
})
.WithName("PlayFromHand");

app.MapPost("/games/{gameId:guid}/play/discard",
    async (
        Guid gameId,
        PlayFromDiscardDto body,
        HttpContext ctx,
        ConcurrentDictionary<Guid, GameRoom> rooms,
        ConcurrentDictionary<string, Guid> codeIndex,
        IHubContext<GameHub> hub,
        ILogger<Program> logger
    ) =>
{
    if (!TryRequireSeat(gameId, ctx, rooms, out GameRoom? room, out int seat, out var error)) return error!;
    try
    {
        room!.Game.PlayFromDiscard(seat, body.DiscardPileIndex, body.BuildPileIndex);
        await AfterMove(gameId, room, hub, rooms, codeIndex);
        return Results.Ok();
    }
    catch (InvalidOperationException ex)
    {
        logger.LogWarning(ex, "Invalid move (PlayFromDiscard) by seat {Seat} in game {GameId}", seat, gameId);
        return Results.BadRequest(new { error = "InvalidMove" });
    }
})
.WithName("PlayFromDiscard");

app.MapPost("/games/{gameId:guid}/discard",
    async (
        Guid gameId,
        DiscardDto body,
        HttpContext ctx,
        ConcurrentDictionary<Guid, GameRoom> rooms,
        ConcurrentDictionary<string, Guid> codeIndex,
        IHubContext<GameHub> hub,
        ILogger<Program> logger
    ) =>
{
    if (!TryRequireSeat(gameId, ctx, rooms, out GameRoom? room, out int seat, out var error)) return error!;
    if (!Card.IsValidCard(body.CardValue)) return Results.BadRequest(new { error = "InvalidCard" });
    try
    {
        room!.Game.Discard(seat, new Card(body.CardValue), body.DiscardPileIndex);
        await AfterMove(gameId, room, hub, rooms, codeIndex);
        return Results.Ok();
    }
    catch (InvalidOperationException ex)
    {
        logger.LogWarning(ex, "Invalid move (Discard) by seat {Seat} in game {GameId}", seat, gameId);
        return Results.BadRequest(new { error = "InvalidMove" });
    }
})
.WithName("Discard");

app.Run();

static bool TryRequireSeat(
    Guid gameId,
    HttpContext ctx,
    ConcurrentDictionary<Guid, GameRoom> rooms,
    out GameRoom? room,
    out int seat,
    out IResult? error)
{
    seat = -1;
    error = null;
    if (!rooms.TryGetValue(gameId, out room))
    {
        error = Results.NotFound(new { error = "GameNotFound" });
        return false;
    }
    var user = ctx.GetCurrentUser();
    var s = room.SeatOf(user.Id);
    if (s == null)
    {
        error = Results.StatusCode(StatusCodes.Status403Forbidden);
        return false;
    }
    seat = s.Value;
    return true;
}

static async Task AfterMove(
    Guid gameId,
    GameRoom room,
    IHubContext<GameHub> hub,
    ConcurrentDictionary<Guid, GameRoom> rooms,
    ConcurrentDictionary<string, Guid> codeIndex)
{
    room.TouchActivity();
    await BroadcastGameUpdate(gameId, room.Game, hub);
    if (room.Game.WinnerIndex != null)
    {
        codeIndex.TryRemove(room.JoinCode, out _);
        rooms.TryRemove(gameId, out _);
    }
}

static async Task BroadcastGameUpdate(Guid gameId, Game game, IHubContext<GameHub> hub)
{
    await hub.Clients.Group(gameId.ToString()).SendAsync("GameStateChanged", BuildGameStateDto(game));
    for (int i = 0; i < game.PlayerCount; i++)
    {
        await hub
            .Clients
            .Group($"{gameId}:player:{i}")
            .SendAsync("PlayerStateChanged", BuildPlayerStateDto(game, i));
    }
}

static PlayerStateDto BuildPlayerStateDto(Game game, int index)
{
    Player player = game.GetPlayerByIndex(index);
    return new PlayerStateDto(
        player.Name,
        player.StockPile.CardsInPile,
        player.StockPile.CardsInPile == 0 ? null : player.StockPile.GetTopCard().Value,
        player.DiscardPiles.Select(dp => new PlayerDiscardPileDto(dp.CardsInPile == 0 ? null : dp.GetTopCard().Value, dp.Cards.Select(c => c.Value).ToList())).ToArray(),
        new PlayerHandDto(player.Hand.Cards.Select(c => c.Value).ToList()),
        game.PlayerTurnIndex == index,
        index
    );
}

static GameStateDto BuildGameStateDto(Game game)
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
                    .Select(dp => new GameDiscardPileDto(
                        dp.CardsInPile == 0 ? null : dp.GetTopCard().Value)
                    )
                    .ToArray()
                )
        ).ToArray(),
        state.CurrentPlayerIndex,
        state.BuildPiles.Select(bp => new GameBuildPileDto(
            bp.CardsInPile,
            bp.CardsInPile == 0 ? null : bp.GetTopCard().Value
        )).ToArray(),
        state.WinnerIndex
    );
}
