using DevSphere.Shared.Contracts.Enums;

namespace DevSphere.Billing.Api.Services;

public class PlanEnforcerService
{
    private readonly UsageMeterService _usageMeter;

    public PlanEnforcerService(UsageMeterService usageMeter)
    {
        _usageMeter = usageMeter;
    }

    public async Task<bool> CheckLimitAsync(Guid organizationId, PlanTier plan, UsageResourceType resourceType)
    {
        var currentUsage = await _usageMeter.GetCurrentUsageAsync(organizationId, resourceType);
        var limit = GetLimit(plan, resourceType);
        return currentUsage < limit;
    }

    private static long GetLimit(PlanTier plan, UsageResourceType resourceType)
    {
        return (plan, resourceType) switch
        {
            (PlanTier.Free, UsageResourceType.AiTokens) => 500_000,
            (PlanTier.Free, UsageResourceType.ComputeMinutes) => 600,
            (PlanTier.Free, UsageResourceType.StorageBytes) => 500L * 1024 * 1024,
            (PlanTier.Free, UsageResourceType.Deployments) => 0,

            (PlanTier.Pro, UsageResourceType.AiTokens) => 5_000_000,
            (PlanTier.Pro, UsageResourceType.ComputeMinutes) => 6000,
            (PlanTier.Pro, UsageResourceType.StorageBytes) => 5L * 1024 * 1024 * 1024,
            (PlanTier.Pro, UsageResourceType.Deployments) => 5,

            (PlanTier.Team, UsageResourceType.AiTokens) => 20_000_000,
            (PlanTier.Team, UsageResourceType.ComputeMinutes) => 30000,
            (PlanTier.Team, UsageResourceType.StorageBytes) => 50L * 1024 * 1024 * 1024,
            (PlanTier.Team, UsageResourceType.Deployments) => 20,

            (PlanTier.Enterprise, _) => long.MaxValue,

            _ => 0
        };
    }
}
