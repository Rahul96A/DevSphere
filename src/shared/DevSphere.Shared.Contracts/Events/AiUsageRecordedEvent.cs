using DevSphere.Shared.Contracts.Enums;

namespace DevSphere.Shared.Contracts.Events;

public record AiUsageRecordedEvent(Guid OrganizationId, Guid UserId, AiProvider Provider, int InputTokens, int OutputTokens, DateTime RecordedAt);
