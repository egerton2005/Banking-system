using Lab5.Domain.Models;

namespace Lab5.Application.Abstractions.Persistence;

public interface ISessionRepository
{
    void Add(Session session);

    Session? Query(Guid sessionId);
}