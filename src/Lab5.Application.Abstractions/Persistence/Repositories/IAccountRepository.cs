using Lab5.Domain.Models;
using Lab5.Domain.ValueObjects;

namespace Lab5.Application.Abstractions.Persistence.Repositories;

public interface IAccountRepository
{
    Account Add(Account account);

    void Update(Account account);

    Account? Query(AccountId id);
}