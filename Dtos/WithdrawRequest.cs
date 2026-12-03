using System.ComponentModel.DataAnnotations;

namespace AccountManagementService.Dtos;

public sealed class WithdrawRequest
{
    [Required]
    public CustomerInfoRequest? Customer { get; init; }

    [Range(typeof(decimal), "0.01", "999999999999.99")]
    public decimal Amount { get; init; }
}
