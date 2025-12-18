namespace Lab5.Application.Contracts.Sessions.Operations;

public static class CreateUserSession
{
    public readonly record struct Request(long Id, string Password);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(Guid SessionId) : Response;

        public sealed record AccountNotFound(string Message) : Response;

        public sealed record InvalidPassword(string Message) : Response;
    }
}