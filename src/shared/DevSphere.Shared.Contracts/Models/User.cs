using DevSphere.Shared.Contracts.Enums;

namespace DevSphere.Shared.Contracts.Models;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string AuthProvider { get; set; } = "email";
    public string? AuthProviderId { get; set; }
    public UserRole Role { get; set; } = UserRole.Member;
    public Guid? OrganizationId { get; set; }
    public Organization? Organization { get; set; }
}
