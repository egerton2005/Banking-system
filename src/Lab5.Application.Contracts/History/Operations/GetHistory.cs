using Lab5.Application.Contracts.History.Models;

namespace Lab5.Application.Contracts.History.Operations;

public static class GetHistory
{
    public readonly record struct Request(Guid SessionId, long AccountId);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(IEnumerable<AccountOperationDto> Operations) : Response;

        public sealed record Failure(string Message) : Response;
    }
}