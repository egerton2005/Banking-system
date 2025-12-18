using Lab5.Application.Contracts.History.Operations;

namespace Lab5.Application.Contracts.History;

public interface IHistoryService
{
    GetHistory.Response GetHistory(GetHistory.Request request);
}