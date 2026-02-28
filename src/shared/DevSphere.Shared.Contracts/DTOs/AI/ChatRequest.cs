using DevSphere.Shared.Contracts.Enums;

namespace DevSphere.Shared.Contracts.DTOs.AI;

public record ChatRequest(
    Guid WorkspaceId,
    Guid? ConversationId,
    string Message,
    AiProvider Provider = AiProvider.Claude,
    string? Model = null);
