namespace TechnicalSupport.Models.Auth;

public record AuthResponse
{
    public string Token { get; init; } = string.Empty;

    public DateTime ExpiresAt { get; init; }

    public UserResponse User { get; init; } = new();
}
