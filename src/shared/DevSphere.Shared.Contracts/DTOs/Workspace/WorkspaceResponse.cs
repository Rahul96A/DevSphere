namespace DevSphere.Shared.Contracts.DTOs.Workspace;

public record WorkspaceResponse(
    Guid Id,
    string Name,
    string Slug,
    string? Language,
    string Visibility,
    string Status,
    DateTime CreatedAt,
    DateTime? LastAccessedAt);
