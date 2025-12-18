using Lab5.Domain.Models;
using Lab5.Domain.ValueObjects;

namespace Lab5.Application.Abstractions.Persistence;

public interface IHistoryRepository
{
    void Add(AccountOperation operation);

    IEnumerable<AccountOperation> Query(AccountId id);
}