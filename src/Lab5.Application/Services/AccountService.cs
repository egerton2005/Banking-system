using Lab5.Application.Abstractions.Persistence;
using Lab5.Application.Abstractions.Persistence.Queries;
using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Contracts.Accounts.Operations;
using Lab5.Application.Mapping;
using Lab5.Domain.Models;
using Lab5.Domain.ValueObjects;

namespace Lab5.Application.Services;

public class AccountService : IAccountService
{
    private readonly IPersistenceContext _context;

    public AccountService(IPersistenceContext context)
    {
        _context = context;
    }

    public CreateAccount.Response CreateAccount(CreateAccount.Request request)
    {
        Session? session = _context.Sessions
            .Query(SessionIdQuery.Build(builder => builder.WithId(new SessionId(request.SessionId))))
            .SingleOrDefault();
        if (session is null)
            return new CreateAccount.Response.Unauthorized("Session not found");
        if (!session.Role.CanCreateAccount())
            return new CreateAccount.Response.Forbidden("Forbidden operation");

        if (Password.IsInvalid(request.Password))
            return new CreateAccount.Response.InvalidPassword("Invalid password");

        var account = new Account(
            AccountId.Default,
            new Password(request.Password));

        account = _context.Accounts.Add(account);

        _context.History.Add(new AccountOperation(
            OperationType.Create,
            account.Id));

        return new CreateAccount.Response.Success(account.Id.Value);
    }

    public Deposit.Response Deposit(Deposit.Request request)
    {
        Session? session = _context.Sessions
            .Query(SessionIdQuery.Build(builder => builder.WithId(new SessionId(request.SessionId))))
            .SingleOrDefault();
        var id = new AccountId(request.AccountId);
        if (id != session?.AccountId)
            return new Deposit.Response.Unauthorized("Unauthorized");
        if (!session.Role.CanDeposit())
            return new Deposit.Response.Forbidden("Forbidden operation");

        Account? account = _context.Accounts.
            Query(AccountIdQuery.Build(builder => builder.WithId(id)))
            .SingleOrDefault();
        if (account is null)
            return new Deposit.Response.AccountNotFound("Account not found");

        var amount = new Money(request.Amount);
        account.Deposit(amount);

        _context.Accounts.Update(account);
        _context.History.Add(new AccountOperation(
            OperationType.Deposit,
            id,
            request.Amount));

        return new Deposit.Response.Success(account.MapToDto());
    }

    public GetBalance.Response GetBalance(GetBalance.Request request)
    {
        Session? session = _context.Sessions
            .Query(SessionIdQuery.Build(builder => builder.WithId(new SessionId(request.SessionId))))
            .SingleOrDefault();
        var id = new AccountId(request.AccountId);
        if (id != session?.AccountId)
            return new GetBalance.Response.Unauthorized("Unauthorized");
        if (!session.Role.CanViewBalance())
            return new GetBalance.Response.Forbidden("Forbidden operation");

        Account? account = _context.Accounts.
            Query(AccountIdQuery.Build(builder => builder.WithId(id)))
            .SingleOrDefault();
        if (account is null)
            return new GetBalance.Response.AccountNotFound("Account not found");

        _context.History.Add(new AccountOperation(
            OperationType.ViewBalance,
            id));

        return new GetBalance.Response.Success(account.MapToDto());
    }

    public Withdraw.Response Withdraw(Withdraw.Request request)
    {
        Session? session = _context.Sessions
            .Query(SessionIdQuery.Build(builder => builder.WithId(new SessionId(request.SessionId))))
            .SingleOrDefault();
        var id = new AccountId(request.AccountId);
        if (id != session?.AccountId)
            return new Withdraw.Response.Unauthorized("Unauthorized");
        if (!session.Role.CanWithdraw())
            return new Withdraw.Response.Forbidden("Forbidden operation");

        Account? account = _context.Accounts.
            Query(AccountIdQuery.Build(builder => builder.WithId(id)))
            .SingleOrDefault();
        if (account is null)
            return new Withdraw.Response.AccountNotFound("Account not found");

        var amount = new Money(request.Amount);
        if (!account.Withdraw(amount))
        {
            _context.History.Add(new AccountOperation(
                OperationType.Withdraw,
                id,
                request.Amount));
            return new Withdraw.Response.NotEnoughMoney("Account not enough money");
        }

        _context.Accounts.Update(account);
        _context.History.Add(new AccountOperation(
            OperationType.Withdraw,
            id,
            request.Amount));

        return new Withdraw.Response.Success(account.MapToDto());
    }
}