using DevSphere.Shared.Contracts.DTOs.Billing;
using DevSphere.Shared.Contracts.Enums;

namespace DevSphere.Shared.Contracts.Interfaces;

public interface IBillingService
{
    Task<SubscriptionResponse> GetSubscriptionAsync(Guid organizationId);
    Task RecordUsageAsync(Guid organizationId, Guid userId, UsageResourceType resourceType, long quantity);
    Task<bool> CheckLimitAsync(Guid organizationId, UsageResourceType resourceType);
}
