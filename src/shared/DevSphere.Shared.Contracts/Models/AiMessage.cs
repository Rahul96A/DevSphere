namespace DevSphere.Shared.Contracts.Models;

public class AiMessage : BaseEntity
{
    public Guid ConversationId { get; set; }
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int? TokenCount { get; set; }
    public AiConversation? Conversation { get; set; }
}
