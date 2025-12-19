using Lab5.Application.Abstractions.Persistence.Repositories;
using Lab5.Domain.Models;
using Lab5.Domain.ValueObjects;

namespace Lab5.Infrastructure.Persistence.Repositories;

public class HistoryRepository : IHistoryRepository
{
    private readonly List<AccountOperation> _history;

    public HistoryRepository()
    {
        _history = new List<AccountOperation>();
    }

    public void Add(AccountOperation operation)
    {
        _history.Add(operation);
    }

    public IEnumerable<AccountOperation> Query(AccountId id)
    {
        return _history.Where(x => x.Id == id);
    }
}