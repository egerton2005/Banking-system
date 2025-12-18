using Lab5.Application.Contracts.Accounts.Models;
using Lab5.Domain.Models;

namespace Lab5.Application.Mapping;

public static class AccountMoneyMappingExtension
{
    public static AccountMoneyDto MapToDto(this Account account)
        => new AccountMoneyDto(account.Id.Value, account.Balance.Amount);
}