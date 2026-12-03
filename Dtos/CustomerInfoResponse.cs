namespace AccountManagementService.Dtos;

public sealed record CustomerInfoResponse(Guid Id, string Name, string Email, string? Phone);
