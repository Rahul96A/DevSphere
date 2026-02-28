namespace DevSphere.Shared.Contracts.Models;

public class AiConversation : BaseEntity
{
    public Guid WorkspaceId { get; set; }
    public Guid UserId { get; set; }
    public string? Title { get; set; }
    public string Model { get; set; } = string.Empty;
    public long TotalInputTokens { get; set; }
    public long TotalOutputTokens { get; set; }
    public ICollection<AiMessage> Messages { get; set; } = new List<AiMessage>();
}
