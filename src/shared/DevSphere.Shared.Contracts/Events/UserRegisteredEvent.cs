namespace DevSphere.Shared.Contracts.Events;

public record UserRegisteredEvent(Guid UserId, string Email, string DisplayName, DateTime RegisteredAt);
