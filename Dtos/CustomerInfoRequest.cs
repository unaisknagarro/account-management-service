using System.ComponentModel.DataAnnotations;

namespace AccountManagementService.Dtos;

public sealed class CustomerInfoRequest
{
    public Guid Id { get; init; }

    [Required]
    [StringLength(100)]
    [RegularExpression(@".*\S.*", ErrorMessage = "Name cannot be blank.")]
    public string Name { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(254)]
    public string Email { get; init; } = string.Empty;

    [Phone]
    [StringLength(30)]
    public string? Phone { get; init; }
}
