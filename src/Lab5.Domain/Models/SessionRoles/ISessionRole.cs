using Lab5.Domain.ValueObjects;

namespace Lab5.Domain.Models.SessionRoles;

public interface ISessionRole
{
    SessionRole Role { get; }

    bool CanDeposit();

    bool CanWithdraw();

    bool CanViewBalance();

    bool CanCreateAccount();

    bool CanViewHistory();
}