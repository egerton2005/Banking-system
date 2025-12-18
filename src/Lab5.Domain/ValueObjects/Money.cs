namespace Lab5.Domain.ValueObjects;

public class Money
{
    public Money(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "The amount cannot be negative.");

        Amount = amount;
    }

    public decimal Amount { get; private set; }

    public static Money operator +(Money a, Money b)
        => new Money(a.Amount + b.Amount);

    public static Money operator -(Money a, Money b)
        => new Money(a.Amount - b.Amount);

    public static bool operator <(Money a, Money b)
        => a.Amount < b.Amount;

    public static bool operator >(Money a, Money b)
        => a.Amount > b.Amount;
}