using Lab5.Application.Abstractions.Persistence.Repositories;
using Lab5.Domain.Models;
using Lab5.Domain.ValueObjects;

namespace Lab5.Infrastructure.Persistence.Repositories;

public class SessionRepository : ISessionRepository
{
    private readonly Dictionary<SessionId, Session> _sessions;

    public SessionRepository()
    {
        _sessions = new Dictionary<SessionId, Session>();
    }

    public void Add(Session session)
    {
        _sessions.Add(session.Id, session);
    }

    public Session? Query(SessionId sessionId)
    {
        _sessions.TryGetValue(sessionId, out Session? session);
        return session;
    }
}