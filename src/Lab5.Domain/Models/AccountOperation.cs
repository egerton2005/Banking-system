using Lab5.Domain.ValueObjects;

namespace Lab5.Domain.Models;

public record AccountOperation(OperationType Type, AccountId Id, decimal? Amount = null);