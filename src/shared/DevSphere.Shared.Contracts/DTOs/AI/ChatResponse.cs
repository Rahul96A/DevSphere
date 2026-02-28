namespace DevSphere.Shared.Contracts.DTOs.AI;

public record ChatResponse(
    Guid ConversationId,
    string MessageId,
    string Content,
    string Model,
    int InputTokens,
    int OutputTokens);
