namespace DevSphere.Shared.Contracts.Models;

public class WorkspaceFile : BaseEntity
{
    public Guid WorkspaceId { get; set; }
    public string Path { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public string? ContentHash { get; set; }
    public string BlobKey { get; set; } = string.Empty;
    public Workspace? Workspace { get; set; }
}
