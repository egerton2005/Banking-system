using System.Text;

namespace Lab5.Application.Contracts.History.Models;

public sealed record AccountOperationDto(string Type, long Id, decimal? Amount = null)
{
    public override string ToString()
    {
        StringBuilder builder = new StringBuilder()
            .AppendFormat("Account: {0} ", Id)
            .AppendFormat("Operation: {0} ", Type);

        if (Amount is not null)
            builder.AppendFormat("Amount: {0} ", Amount);
        return builder.ToString();
    }
}