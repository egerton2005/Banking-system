using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Lab5.Presentation.Web.Api.Models;

public class CreateAccountRequest
{
    [Required]
    public Guid SessionId { get; set; }

    [NotNull]
    [Required]
    public string? Password { get; set; }
}