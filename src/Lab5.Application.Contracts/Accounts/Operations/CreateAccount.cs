namespace Lab5.Application.Contracts.Accounts.Operations;

public static class CreateAccount
{
    public readonly record struct Request(Guid SessionId, string Password);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(long AccountId) : Response;

        public sealed record Unauthorized(string Message) : Response;

        public sealed record Forbidden(string Message) : Response;

        public sealed record InvalidPassword(string Message) : Response;
    }
}