using Lab5.Application.Abstractions.Persistence.Queries;
using Lab5.Application.Abstractions.Persistence.Repositories;
using Lab5.Domain.Models;
using Lab5.Domain.ValueObjects;

namespace Lab5.Infrastructure.Persistence.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly Dictionary<AccountId, Account> _accounts;

    public AccountRepository()
    {
        _accounts = new Dictionary<AccountId, Account>();
    }

    public Account Add(Account account)
    {
        account = new Account(
            new AccountId(_accounts.Count + 1),
            account.Password,
            account.Balance);

        _accounts.Add(account.Id, account);

        return account;
    }

    public void Update(Account account)
    {
        if (!_accounts.ContainsKey(account.Id))
            throw new InvalidOperationException("Account not found");

        _accounts[account.Id] = account;
    }

    public IEnumerable<Account> Query(AccountIdQuery query)
    {
        return _accounts.Values
            .Where(x => query.Ids is [] || query.Ids.Contains(x.Id));
    }
}