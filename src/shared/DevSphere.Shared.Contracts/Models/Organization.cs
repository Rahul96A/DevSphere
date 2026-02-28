using DevSphere.Shared.Contracts.Enums;

namespace DevSphere.Shared.Contracts.Models;

public class Organization : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public PlanTier Plan { get; set; } = PlanTier.Free;
    public string? StripeCustomerId { get; set; }
    public ICollection<User> Members { get; set; } = new List<User>();
}
