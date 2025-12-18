using Lab5.Domain.ValueObjects;

namespace Lab5.Domain.Models.SessionRoles;

public class UserSessionRole : ISessionRole
{
    public SessionRole Role => SessionRole.User;

    public bool CanDeposit() => true;

    public bool CanWithdraw() => true;

    public bool CanViewBalance() => true;

    public bool CanCreateAccount() => false;

    public bool CanViewHistory() => true;
}