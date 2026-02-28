namespace DevSphere.Shared.Contracts.Events;

public record WorkspaceCreatedEvent(Guid WorkspaceId, Guid UserId, string Name, DateTime CreatedAt);
