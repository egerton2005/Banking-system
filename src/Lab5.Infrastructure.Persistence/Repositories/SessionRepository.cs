using Lab5.Application.Abstractions.Persistence.Queries;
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

    public IEnumerable<Session> Query(SessionIdQuery query)
    {
        return _sessions.Values
            .Where(x => query.Ids is [] || query.Ids.Contains(x.Id));
    }
}