namespace AccountManagementService.Models;

public sealed record Account(
    Guid Id,
    CustomerDetails Customer,
    decimal Balance,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
