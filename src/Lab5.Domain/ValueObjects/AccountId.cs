namespace Lab5.Domain.ValueObjects;

public readonly record struct AccountId(long Value)
{
    public static readonly AccountId Default = new(default);
}
