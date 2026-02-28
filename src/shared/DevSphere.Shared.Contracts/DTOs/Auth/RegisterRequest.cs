namespace DevSphere.Shared.Contracts.DTOs.Auth;

public record RegisterRequest(string Email, string Password, string DisplayName);
