
namespace PAHub.Domain.Entities;

public class AdminUser
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public int FailedLoginAttempts { get; set; }

    public DateTime? LockoutUntil { get; set; }

    public int AccessTokenVersion { get; set; }

    public string? RefreshTokenHash { get; set; }

    public DateTime? RefreshTokenExpiry { get; set; }

    // OTP details
    public string? OtpHash { get; set; }

    public DateTime? OtpExpiry { get; set; }

    // OTP resend limit
    public int OtpRequestCount { get; set; } = 0;

    public DateTime? OtpBlockedUntil { get; set; }

    // OTP verification limit
    public int OtpFailedAttempts { get; set; } = 0;

    public bool OtpVerificationBlocked { get; set; } = false;

    // Password reset details
    public string? ResetTokenHash { get; set; }

    public DateTime? ResetTokenExpiry { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
