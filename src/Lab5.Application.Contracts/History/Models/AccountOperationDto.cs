namespace Lab5.Application.Contracts.History.Models;

public sealed record AccountOperationDto(int OperationType, decimal? Amount);