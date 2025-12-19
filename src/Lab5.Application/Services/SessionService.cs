using Lab5.Application.Abstractions.Persistence;
using Lab5.Application.Abstractions.Persistence.Queries;
using Lab5.Application.Contracts.Sessions;
using Lab5.Application.Contracts.Sessions.Operations;
using Lab5.Domain.Models;
using Lab5.Domain.Models.SessionRoles;
using Lab5.Domain.ValueObjects;

namespace Lab5.Application.Services;

public class SessionService : ISessionService
{
    private readonly IPersistenceContext _context;
    private readonly Password _systemPassword;

    public SessionService(IPersistenceContext context, Password password)
    {
        _context = context;
        _systemPassword = password;
    }

    public CreateUserSession.Response CreateUserSession(CreateUserSession.Request request)
    {
        var id = new AccountId(request.Id);
        Account? account = _context.Accounts.
            Query(AccountIdQuery.Build(builder => builder.WithId(id)))
            .SingleOrDefault();
        if (account is null)
            return new CreateUserSession.Response.AccountNotFound("Account not found");
        if (!account.ValidatePassword(new Password(request.Password)))
            return new CreateUserSession.Response.InvalidPassword("Invalid password");

        var session = new Session(
            new SessionId(Guid.NewGuid()),
            new UserSessionRole(),
            id);

        _context.Sessions.Add(session);

        return new CreateUserSession.Response.Success(session.Id.Value);
    }

    public CreateAdminSession.Response CreateAdminSession(CreateAdminSession.Request request)
    {
        if (_systemPassword != new Password(request.SystemPassword))
            return new CreateAdminSession.Response.InvalidPassword("System password does not match");

        var session = new Session(
            new SessionId(Guid.NewGuid()),
            new AdminSessionRole());

        _context.Sessions.Add(session);

        return new CreateAdminSession.Response.Success(session.Id.Value);
    }
}