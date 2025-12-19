using Lab5.Domain.Models.SessionRoles;
using Lab5.Domain.ValueObjects;

namespace Lab5.Domain.Models;

public class Session
{
    public Session(SessionId id, ISessionRole role, AccountId? accountId = null)
    {
        Id = id;
        Role = role;
        AccountId = accountId;
    }

    public SessionId Id { get; }

    public ISessionRole Role { get; }

    public AccountId? AccountId { get; }
}