namespace DevSphere.Shared.Contracts.DTOs.Workspace;

public record FileResponse(Guid Id, string Path, long SizeBytes, DateTime UpdatedAt);

public record FileContentResponse(Guid Id, string Path, string Content, long SizeBytes);
