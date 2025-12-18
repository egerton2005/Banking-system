using Lab5.Domain.ValueObjects;
using System.Text;

namespace Lab5.Domain.Models;

public record AccountOperation(OperationType Type, AccountId Id, decimal? Amount = null)
{
    public override string ToString()
    {
        StringBuilder builder = new StringBuilder()
            .AppendFormat("Account: {0} ", Id.Value)
            .AppendFormat("Operation: {0} ", Type);

        if (Amount is not null)
            builder.AppendFormat("Amount: {0} ", Amount);
        return builder.ToString();
    }
}