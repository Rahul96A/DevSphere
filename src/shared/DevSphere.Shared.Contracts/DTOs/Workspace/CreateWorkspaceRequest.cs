namespace DevSphere.Shared.Contracts.DTOs.Workspace;

public record CreateWorkspaceRequest(string Name, string? Language, string? TemplateId, string Visibility = "private");
