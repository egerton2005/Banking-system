using Lab5.Application.Abstractions.Persistence;
using Lab5.Application.Abstractions.Persistence.Repositories;

namespace Lab5.Infrastructure.Persistence.Persistence;

public class PersistenceContext : IPersistenceContext
{
    public PersistenceContext(
        IAccountRepository accountRepository,
        IHistoryRepository historyRepository,
        ISessionRepository sessionRepository)
    {
        Accounts = accountRepository;
        History = historyRepository;
        Sessions = sessionRepository;
    }

    public IAccountRepository Accounts { get; }

    public IHistoryRepository History { get; }

    public ISessionRepository Sessions { get; }
}