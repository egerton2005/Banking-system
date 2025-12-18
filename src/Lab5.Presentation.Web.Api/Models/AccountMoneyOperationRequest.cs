using System.ComponentModel.DataAnnotations;

namespace Lab5.Presentation.Web.Api.Models;

public sealed class AccountMoneyOperationRequest
{
    [Required]
    public Guid SessionId { get; set; }

    [Range(1, long.MaxValue)]
    public long AccountId { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }
}