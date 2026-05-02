using SkipBo.Api.Auth;
using SkipBo.Core;

namespace SkipBo.Api;

public class GameRoom
{
    public Guid Id { get; }
    public string JoinCode { get; }
    public int Capacity { get; }
    public Game Game { get; }

    private readonly Dictionary<Guid, int> _seats = new Dictionary<Guid, int>();
    private readonly Lock _lock = new Lock();

    public DateTime LastActivity { get; private set; } = DateTime.UtcNow;

    public GameRoom(Guid id, string joinCode, int capacity, Game game)
    {
        Id = id;
        JoinCode = joinCode;
        Capacity = capacity;
        Game = game;
    }

    public void TouchActivity()
    {
        LastActivity = DateTime.UtcNow;
    }

    public bool IsFull
    {
        get { lock (_lock) return _seats.Count >= Capacity; }
    }

    public IReadOnlyDictionary<Guid, int> Seats
    {
        get { lock (_lock) return _seats.ToDictionary(kv => kv.Key, kv => kv.Value); }
    }

    public int? SeatOf(Guid userId)
    {
        lock (_lock)
        {
            return _seats.TryGetValue(userId, out var seat) ? seat : null;
        }
    }

    public JoinResult TryJoin(CurrentUser user)
    {
        lock (_lock)
        {
            if (_seats.TryGetValue(user.Id, out var existing))
                return new JoinResult(JoinStatus.AlreadySeated, existing);

            if (_seats.Count >= Capacity)
                return new JoinResult(JoinStatus.Full, -1);

            int seat = _seats.Count;
            _seats[user.Id] = seat;
            Game.SetPlayerName(seat, user.DisplayName);
            return new JoinResult(JoinStatus.Joined, seat);
        }
    }
}

public enum JoinStatus { Joined, AlreadySeated, Full }
public record JoinResult(JoinStatus Status, int SeatIndex);
