using System.Collections.Concurrent;

namespace CrewlyAPI.Modules.Ad.Storage;

public class RewardSession
{
    public int UserId { get; set; }
    public int AdId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
}

public class RewardSessionStore
{
    private readonly ConcurrentDictionary<int, RewardSession> _sessions = new();

    public bool TryGet(int userId, out RewardSession session)
        => _sessions.TryGetValue(userId, out session!);
    
    public bool TryStart(RewardSession session)
        => _sessions.TryAdd(session.UserId, session);
    
    public bool TryValidate(int userId, out RewardSession? session)
    {
        session = null;

        if (!_sessions.TryGetValue(userId, out var existing))
            return false;
        
        if (DateTime.UtcNow < existing.ExpiresAt)
            return false;
        
        if (!_sessions.TryRemove(new KeyValuePair<int, RewardSession>(userId, existing)))
            return false;
        
        session = existing;
        return true;
    }
}