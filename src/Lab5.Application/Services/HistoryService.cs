using Lab5.Application.Abstractions.Persistence;
using Lab5.Application.Abstractions.Persistence.Queries;
using Lab5.Application.Contracts.History;
using Lab5.Application.Contracts.History.Models;
using Lab5.Application.Contracts.History.Operations;
using Lab5.Application.Mapping;
using Lab5.Domain.Models;
using Lab5.Domain.ValueObjects;

namespace Lab5.Application.Services;

public class HistoryService : IHistoryService
{
    private readonly IPersistenceContext _context;

    public HistoryService(IPersistenceContext context)
    {
        _context = context;
    }

    public GetHistory.Response GetHistory(GetHistory.Request request)
    {
        Session? session = _context.Sessions
            .Query(SessionIdQuery.Build(builder => builder.WithId(new SessionId(request.SessionId))))
            .SingleOrDefault();
        var id = new AccountId(request.AccountId);
        if (id != session?.AccountId)
            return new GetHistory.Response.Unauthorized("Unauthorized");
        if (!session.Role.CanViewHistory())
            return new GetHistory.Response.Forbidden("Forbidden operation");

        AccountOperationDto[] mappingDto = _context.History
            .Query(AccountIdQuery.Build(builder => builder.WithId(id)))
            .Where(x => x.Id == id)
            .Select(operation => operation.MapToDto())
            .ToArray();

        _context.History.Add(new AccountOperation(
            OperationType.ViewHistory,
            id));

        return new GetHistory.Response.Success(mappingDto);
    }
}