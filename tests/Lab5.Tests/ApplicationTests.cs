using Lab5.Application.Abstractions.Persistence;
using Lab5.Application.Abstractions.Persistence.Queries;
using Lab5.Application.Abstractions.Persistence.Repositories;
using Lab5.Application.Contracts.Accounts.Operations;
using Lab5.Application.Services;
using Lab5.Domain.Models;
using Lab5.Domain.Models.SessionRoles;
using Lab5.Domain.ValueObjects;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests;

public class ApplicationTests
{
    private readonly IAccountRepository _accountRepo;
    private readonly IHistoryRepository _historyRepo;
    private readonly ISessionRepository _sessionRepo;
    private readonly IPersistenceContext _context;
    private readonly AccountService _service;
    private readonly SessionId _sessionId = new SessionId(Guid.NewGuid());
    private readonly AccountId _accountId = AccountId.Default;

    public ApplicationTests()
    {
        _accountRepo = Substitute.For<IAccountRepository>();
        _historyRepo = Substitute.For<IHistoryRepository>();
        _sessionRepo = Substitute.For<ISessionRepository>();

        _context = Substitute.For<IPersistenceContext>();
        _context.Accounts.Returns(_accountRepo);
        _context.History.Returns(_historyRepo);
        _context.Sessions.Returns(_sessionRepo);

        _service = new AccountService(_context);

        _sessionRepo.Query(Arg.Any<SessionIdQuery>())
            .Returns([new Session(_sessionId, new UserSessionRole(), _accountId)]);
    }

    [Fact]
    public void Withdraw_EnoughMoney()
    {
        var account = new Account(_accountId, new Password("1234"), new Money(1000));
        _accountRepo.Query(Arg.Any<AccountIdQuery>()).Returns([account]);

        Withdraw.Response result = _service.Withdraw(new Withdraw.Request
        {
            SessionId = _sessionId.Value,
            AccountId = _accountId.Value,
            Amount = 500,
        });

        Assert.IsType<Withdraw.Response.Success>(result);
        Assert.Equal(500, account.Balance.Amount);
        _accountRepo.Received(1).Update(account);
        _historyRepo.Received()
            .Add(Arg.Is<AccountOperation>(
                op => op.Type == OperationType.Withdraw &&
                                      op.Id == _accountId &&
                                      op.Amount == 500));
    }

    [Fact]
    public void Withdraw_NotEnoughMoney()
    {
        var account = new Account(_accountId, new Password("1234"), new Money(300));
        _accountRepo.Query(Arg.Any<AccountIdQuery>()).Returns([account]);

        Withdraw.Response result = _service.Withdraw(new Withdraw.Request
        {
            SessionId = _sessionId.Value,
            AccountId = _accountId.Value,
            Amount = 500,
        });

        Assert.IsType<Withdraw.Response.NotEnoughMoney>(result);
        Assert.Equal(300, account.Balance.Amount);
        _accountRepo.DidNotReceive().Update(account);
        _historyRepo.Received()
            .Add(Arg.Is<AccountOperation>(
                op => op.Type == OperationType.Withdraw &&
                                      op.Id == _accountId &&
                                      op.Amount == 500));
    }

    [Fact]
    public void Deposit_Should_UpdateBalance()
    {
        var account = new Account(_accountId, new Password("1234"), new Money(1000));
        _accountRepo.Query(Arg.Any<AccountIdQuery>()).Returns([account]);

        Deposit.Response result = _service.Deposit(new Deposit.Request
        {
            SessionId = _sessionId.Value,
            AccountId = _accountId.Value,
            Amount = 400,
        });

        Assert.IsType<Deposit.Response.Success>(result);
        Assert.Equal(1400, account.Balance.Amount);
        _accountRepo.Received(1).Update(account);
        _historyRepo.Received().Add(Arg.Is<AccountOperation>(
            op => op.Type == OperationType.Deposit &&
                                  op.Id == _accountId &&
                                  op.Amount == 400));
    }
}