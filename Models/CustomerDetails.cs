namespace AccountManagementService.Models;

public sealed record CustomerDetails(Guid Id, string Name, string Email, string? Phone);
