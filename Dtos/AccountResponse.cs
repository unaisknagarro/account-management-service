namespace AccountManagementService.Dtos;

public sealed record AccountResponse(
    Guid Id,
    decimal Balance,
    CustomerInfoResponse Customer,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
