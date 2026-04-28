using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;
using SkipBo.Api;
using SkipBo.Api.Auth;

public class GameHub : Hub
{
    private readonly ConcurrentDictionary<Guid, GameRoom> _rooms;
    private readonly ILogger<GameHub> _logger;

    public GameHub(ConcurrentDictionary<Guid, GameRoom> rooms, ILogger<GameHub> logger)
    {
        _rooms = rooms;
        _logger = logger;
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        if (exception is not null)
            _logger.LogInformation(exception, "Hub connection {ConnectionId} disconnected with error", Context.ConnectionId);
        else
            _logger.LogInformation("Hub connection {ConnectionId} disconnected", Context.ConnectionId);
        return base.OnDisconnectedAsync(exception);
    }

    public async Task JoinGame(string gameId)
    {
        var http = Context.GetHttpContext()
            ?? throw new HubException("No HTTP context");
        var user = http.GetCurrentUser();

        if (!Guid.TryParse(gameId, out var id) || !_rooms.TryGetValue(id, out var room))
            throw new HubException("Game not found");

        var seat = room.SeatOf(user.Id);
        if (seat == null) throw new HubException("Not seated in this game");

        await Groups.AddToGroupAsync(Context.ConnectionId, gameId);
        await Groups.AddToGroupAsync(Context.ConnectionId, $"{gameId}:player:{seat}");
    }
}
