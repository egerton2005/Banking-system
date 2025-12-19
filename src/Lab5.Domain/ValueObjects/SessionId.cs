namespace Lab5.Domain.ValueObjects;

public readonly record struct SessionId(Guid Value)
{
    public static readonly SessionId Default = new(default);
}