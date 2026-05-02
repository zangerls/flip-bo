using System.Collections.Concurrent;

namespace SkipBo.Api;

public class GameCleanupService(
    ConcurrentDictionary<Guid, GameRoom> rooms,
    ConcurrentDictionary<string, Guid> codeIndex,
    ILogger<GameCleanupService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan MaxInactivity = TimeSpan.FromMinutes(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(Interval, stoppingToken);
            Sweep();
        }
    }

    private void Sweep()
    {
        var cutoff = DateTime.UtcNow - MaxInactivity;
        int removed = 0;

        foreach (var (id, room) in rooms)
        {
            if (room.LastActivity < cutoff)
            {
                rooms.TryRemove(id, out _);
                codeIndex.TryRemove(room.JoinCode, out _);
                removed++;
            }
        }

        if (removed > 0)
            logger.LogInformation("Swept {Count} stale game(s)", removed);
    }
}
