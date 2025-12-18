namespace Lab5.Domain.ValueObjects;

public class Password
{
    private readonly string _value;

    public Password(string value)
    {
        if (IsInvalid(value))
            throw new ArgumentException("Password must not contain spaces and not be empty");

        _value = value;
    }

    public static bool IsInvalid(string value)
        => string.IsNullOrEmpty(value) || value.Contains(' ', StringComparison.CurrentCulture);

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Password)obj);
    }

    public override int GetHashCode()
    {
        return _value.GetHashCode(StringComparison.CurrentCulture);
    }

    public static bool operator ==(Password p1, Password p2)
        => p1._value == p2._value;

    public static bool operator !=(Password p1, Password p2) => !(p1 == p2);

    private bool Equals(Password other)
    {
        if (ReferenceEquals(this, other)) return true;
        return _value == other._value;
    }
}