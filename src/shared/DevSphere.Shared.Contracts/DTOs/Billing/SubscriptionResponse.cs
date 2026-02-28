namespace DevSphere.Shared.Contracts.DTOs.Billing;

public record SubscriptionResponse(
    string PlanName,
    string Status,
    DateTime? CurrentPeriodEnd,
    UsageSummary Usage);

public record UsageSummary(
    long AiTokensUsed,
    long AiTokensLimit,
    long ComputeMinutesUsed,
    long ComputeMinutesLimit,
    long StorageBytesUsed,
    long StorageBytesLimit);
