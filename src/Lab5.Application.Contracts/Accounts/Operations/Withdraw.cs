using Lab5.Application.Contracts.Accounts.Models;

namespace Lab5.Application.Contracts.Accounts.Operations;

public static class Withdraw
{
    public readonly record struct Request(Guid SessionId, long AccountId, decimal Amount);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(AccountMoneyDto Account) : Response;

        public sealed record Failure(string Message) : Response;
    }
}