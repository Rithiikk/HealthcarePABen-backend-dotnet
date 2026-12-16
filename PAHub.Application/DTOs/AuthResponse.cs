
namespace PAHub.Application.DTOs;

public class AuthResponse
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public string? AccessToken { get; set; }

    public string? RefreshToken { get; set; }

    public DateTime? AccessTokenExpiry { get; set; }

    public string? ResetToken { get; set; }
}
