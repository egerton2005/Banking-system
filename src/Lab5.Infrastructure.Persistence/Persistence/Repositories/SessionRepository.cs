using Lab5.Application.Abstractions.Persistence;
using Lab5.Domain.Models;

namespace Lab5.Infrastructure.Persistence.Persistence.Repositories;

public class SessionRepository : ISessionRepository
{
    private readonly Dictionary<Guid, Session> _sessions;

    public SessionRepository()
    {
        _sessions = new Dictionary<Guid, Session>();
    }

    public void Add(Session session)
    {
        _sessions.Add(session.Id, session);
    }

    public Session? Query(Guid sessionId)
    {
        _sessions.TryGetValue(sessionId, out Session? session);
        return session;
    }
}