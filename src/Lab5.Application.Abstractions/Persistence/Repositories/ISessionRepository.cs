using Lab5.Domain.Models;
using Lab5.Domain.ValueObjects;

namespace Lab5.Application.Abstractions.Persistence.Repositories;

public interface ISessionRepository
{
    void Add(Session session);

    Session? Query(SessionId sessionId);
}