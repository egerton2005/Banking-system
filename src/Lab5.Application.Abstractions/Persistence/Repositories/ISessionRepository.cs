using Lab5.Application.Abstractions.Persistence.Queries;
using Lab5.Domain.Models;

namespace Lab5.Application.Abstractions.Persistence.Repositories;

public interface ISessionRepository
{
    void Add(Session session);

    IEnumerable<Session> Query(SessionIdQuery query);
}