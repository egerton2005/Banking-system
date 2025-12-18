using Lab5.Application.Contracts.History.Models;
using Lab5.Domain.Models;

namespace Lab5.Application.Mapping;

public static class AccountOperationMappingExtension
{
    public static AccountOperationDto MapToDto(this AccountOperation operation)
        => new AccountOperationDto(operation.Type.ToString(), operation.Id.Value, operation.Amount);
}