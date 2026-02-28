using DevSphere.Shared.Contracts.Enums;

namespace DevSphere.Shared.Contracts.Models;

public class Workspace : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Language { get; set; }
    public string? TemplateId { get; set; }
    public string Visibility { get; set; } = "private";
    public WorkspaceStatus Status { get; set; } = WorkspaceStatus.Stopped;
    public DateTime? LastAccessedAt { get; set; }
    public Guid OwnerId { get; set; }
    public Guid? OrganizationId { get; set; }
    public ICollection<WorkspaceFile> Files { get; set; } = new List<WorkspaceFile>();
}
