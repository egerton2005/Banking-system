using System.ComponentModel.DataAnnotations;

namespace Lab5.Presentation.Web.Api.Models;

public class AccountViewBalanceRequest
{
    [Required]
    public Guid SessionId { get; set; }

    [Range(1, long.MaxValue)]
    public long AccountId { get; set; }
}