namespace DevSphere.Shared.Contracts.DTOs.Auth;

public record AuthResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt, UserDto User);

public record UserDto(Guid Id, string Email, string DisplayName, string? AvatarUrl, string Role);
