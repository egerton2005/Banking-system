using Lab5.Application.Abstractions.Persistence.Queries;
using Lab5.Application.Abstractions.Persistence.Repositories;
using Lab5.Domain.Models;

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

    public IEnumerable<AccountOperation> Query(AccountIdQuery query)
    {
        return _history.Where(x => query.Ids is [] || query.Ids.Contains(x.Id));
    }
}