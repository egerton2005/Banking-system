using Lab5.Domain.ValueObjects;

namespace Lab5.Domain.Models.SessionRoles;

public class AdminSessionRole : ISessionRole
{
    public SessionRole Role => SessionRole.Admin;

    public bool CanDeposit() => false;

    public bool CanWithdraw() => false;

    public bool CanViewBalance() => false;

    public bool CanCreateAccount() => true;

    public bool CanViewHistory() => false;
}