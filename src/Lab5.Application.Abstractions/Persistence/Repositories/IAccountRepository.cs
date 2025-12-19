using Lab5.Application.Abstractions.Persistence.Queries;
using Lab5.Domain.Models;

namespace Lab5.Application.Abstractions.Persistence.Repositories;

public interface IAccountRepository
{
    Account Add(Account account);

    void Update(Account account);

    IEnumerable<Account> Query(AccountIdQuery query);
}