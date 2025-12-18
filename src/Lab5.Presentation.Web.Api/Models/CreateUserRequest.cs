using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Lab5.Presentation.Web.Api.Models;

public sealed class CreateUserRequest
{
    [Range(1, long.MaxValue)]
    public long Id { get; set; }

    [NotNull]
    [Required]
    public string? Password { get; set; }
}