using Lab5.Domain.ValueObjects;

namespace Lab5.Domain.Models;

public class Account
{
    public Account(AccountId id, Password password, Money? balance = null)
    {
        Id = id;
        Password = password;
        Balance = balance ?? new Money(0);
    }

    public AccountId Id { get; }

    public Password Password { get; }

    public Money Balance { get; private set; }

    public void Deposit(Money amount)
    {
        Balance += amount;
    }

    public bool Withdraw(Money amount)
    {
        if (Balance < amount)
            return false;
        Balance -= amount;
        return true;
    }

    public bool ValidatePassword(Password password)
        => Equals(Password, password);
}