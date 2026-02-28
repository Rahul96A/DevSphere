using DevSphere.Shared.Contracts.Enums;

namespace DevSphere.Shared.Contracts.Models;

public class UsageRecord : BaseEntity
{
    public Guid OrganizationId { get; set; }
    public Guid UserId { get; set; }
    public UsageResourceType ResourceType { get; set; }
    public long Quantity { get; set; }
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
}
