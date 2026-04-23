using Microsoft.AspNetCore.SignalR;

public class GameHub : Hub
{
    public async Task JoinGame(string gameId, int playerIndex)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, gameId);
        await Groups.AddToGroupAsync(Context.ConnectionId, $"{gameId}:player:{playerIndex}");
    }

}