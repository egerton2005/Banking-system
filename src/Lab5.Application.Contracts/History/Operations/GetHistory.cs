using Lab5.Application.Contracts.History.Models;

namespace Lab5.Application.Contracts.History.Operations;

public static class GetHistory
{
    public readonly record struct Request(Guid SessionId, long AccountId);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(IReadOnlyCollection<AccountOperationDto> Operations) : Response;

        public sealed record Unauthorized(string Message) : Response;

        public sealed record Forbidden(string Message) : Response;
    }
}