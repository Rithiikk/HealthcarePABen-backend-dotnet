
namespace PAHub.Domain.Entities;

public class AdminUser
{
    public int AdminId { get; set; }

    public string LoginId { get; set; } = string.Empty;

    public string MemberId { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string? Role { get; set; }

    public bool IsActive { get; set; } = true;

    public int FailedLoginAttempts { get; set; }

    public DateTime? LockoutUntil { get; set; }

    public int AccessTokenVersion { get; set; }

    public string? RefreshTokenHash { get; set; }

    public DateTime? RefreshTokenExpiry { get; set; }

    // OTP details
    public string? OtpHash { get; set; }

    public DateTime? OtpExpiry { get; set; }

    // Password reset details
    public string? ResetTokenHash { get; set; }

    public DateTime? ResetTokenExpiry { get; set; }

    // Last login details
    public DateTime? LastLoginAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    // OTP resend limit
    public int OtpRequestCount { get; set; } = 0;

    public DateTime? OtpBlockedUntil { get; set; }

    // OTP verification limit
    public int OtpFailedAttempts { get; set; } = 0;

    public bool OtpVerificationBlocked { get; set; } = false;
}
