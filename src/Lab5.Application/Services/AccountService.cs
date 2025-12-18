using Lab5.Application.Abstractions.Persistence;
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
        if (Password.IsInvalid(request.Password))
            return new CreateAccount.Response.Failure("Invalid password");

        var account = new Account(
            AccountId.Default,
            new Password(request.Password));

        account = _context.Accounts.Add(account);

        return new CreateAccount.Response.Success(account.Id.Value);
    }

    public Deposit.Response Deposit(Deposit.Request request)
    {
        Session? session = _context.Sessions.Query(request.SessionId);
        var id = new AccountId(request.AccountId);
        if (id != session?.AccountId)
            return new Deposit.Response.Failure("Unauthorized");
        if (session.Role.CanDeposit())
            return new Deposit.Response.Failure("Forbidden");

        Account? account = _context.Accounts.Query(id);
        if (account is null)
            return new Deposit.Response.Failure("Account not found");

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
        Session? session = _context.Sessions.Query(request.SessionId);
        var id = new AccountId(request.AccountId);
        if (id != session?.AccountId)
            return new GetBalance.Response.Failure("Unauthorized");
        if (session.Role.CanViewBalance())
            return new GetBalance.Response.Failure("Forbidden");

        Account? account = _context.Accounts.Query(id);
        if (account is null)
            return new GetBalance.Response.Failure("Account not found");

        _context.History.Add(new AccountOperation(
            OperationType.ViewBalance,
            id));

        return new GetBalance.Response.Success(account.MapToDto());
    }

    public Withdraw.Response Withdraw(Withdraw.Request request)
    {
        Session? session = _context.Sessions.Query(request.SessionId);
        var id = new AccountId(request.AccountId);
        if (id != session?.AccountId)
            return new Withdraw.Response.Failure("Unauthorized");
        if (session.Role.CanWithdraw())
            return new Withdraw.Response.Failure("Forbidden");

        Account? account = _context.Accounts.Query(id);
        if (account is null)
            return new Withdraw.Response.Failure("Account not found");

        var amount = new Money(request.Amount);
        account.Withdraw(amount);

        _context.Accounts.Update(account);
        _context.History.Add(new AccountOperation(
            OperationType.Withdraw,
            id,
            request.Amount));

        return new Withdraw.Response.Success(account.MapToDto());
    }
}