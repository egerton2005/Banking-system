using Lab5.Application.Abstractions.Persistence;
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
        Session? session = _context.Sessions.Query(new SessionId(request.SessionId));
        var id = new AccountId(request.AccountId);
        if (id != session?.AccountId)
            return new GetHistory.Response.Unauthorized("Unauthorized");
        if (!session.Role.CanViewHistory())
            return new GetHistory.Response.Forbidden("Forbidden operation");

        IEnumerable<AccountOperation> operations = _context.History.Query(id);

        _context.History.Add(new AccountOperation(
            OperationType.ViewHistory,
            id));

        IEnumerable<AccountOperationDto> mappingDto = operations.Select(operation => operation.MapToDto());

        return new GetHistory.Response.Success(mappingDto);
    }
}