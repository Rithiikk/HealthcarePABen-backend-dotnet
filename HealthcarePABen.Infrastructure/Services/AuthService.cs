
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

using Microsoft.Extensions.Configuration;

using PAHub.Application.DTOs;
using PAHub.Application.Interfaces;
using PAHub.Domain.Entities;

namespace PAHub.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IAdminRepository _adminRepository;
    private readonly IJwtService _jwtService;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;

    private const int MaxOtpRequests = 5;
    private const int OtpCooldownHours = 24;
    private const int MaxOtpVerificationAttempts = 3;

    public AuthService(
        IAdminRepository adminRepository,
        IJwtService jwtService,
        IEmailService emailService,
        IConfiguration configuration)
    {
        _adminRepository = adminRepository;
        _jwtService = jwtService;
        _emailService = emailService;
        _configuration = configuration;
    }

    // ==========================================
    // 1. ADMIN LOGIN
    // ==========================================

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.LoginId) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return Failure("Login ID and password are required.");
        }

        var admin = await _adminRepository
            .GetByLoginIdAsync(request.LoginId.Trim());

        if (admin == null)
            return Failure("Invalid Login ID or password.");

        if (!admin.IsActive)
            return Failure("Your account is inactive.");

        var now = DateTime.UtcNow;

        if (admin.LockoutUntil.HasValue &&
            admin.LockoutUntil.Value > now)
        {
            return Failure("Account temporarily locked. Try again later.");
        }

        if (admin.LockoutUntil.HasValue &&
            admin.LockoutUntil.Value <= now)
        {
            admin.FailedLoginAttempts = 0;
            admin.LockoutUntil = null;
        }

        bool isPasswordValid = false;

        if (!string.IsNullOrWhiteSpace(admin.PasswordHash))
        {
            try
            {
                isPasswordValid = BCrypt.Net.BCrypt.Verify(
                    request.Password,
                    admin.PasswordHash
                );
            }
            catch (BCrypt.Net.SaltParseException)
            {
                isPasswordValid = false;
            }
            catch (FormatException)
            {
                isPasswordValid = false;
            }
        }

        if (!isPasswordValid)
        {
            admin.FailedLoginAttempts++;

            if (admin.FailedLoginAttempts >= 5)
            {
                admin.LockoutUntil = now.AddMinutes(15);
            }

            admin.UpdatedAt = now;

            await _adminRepository.UpdateAsync(admin);

            return Failure("Invalid Login ID or password.");
        }

        admin.FailedLoginAttempts = 0;
        admin.LockoutUntil = null;

        var accessToken =
            _jwtService.GenerateAccessToken(admin);

        var refreshToken =
            _jwtService.GenerateRefreshToken();

        admin.RefreshTokenHash =
            _jwtService.HashToken(refreshToken);

        admin.RefreshTokenExpiry =
            now.AddDays(7);

        // Update last login date and time
        admin.LastLoginAt = now;
        admin.UpdatedAt = now;

        await _adminRepository.UpdateAsync(admin);

        return new AuthResponse
        {
            Success = true,
            Message = "Login successful.",
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiry = _jwtService.GetAccessTokenExpiry(),

            // Return admin details to Angular
            Username = admin.Username,
            Role = admin.Role,
            LastLoginAt = admin.LastLoginAt
        };
    }

    // ==========================================
    // 2. FORGOT PASSWORD / RESEND OTP
    // ==========================================

    public async Task<AuthResponse> ForgotPasswordAsync(
        ForgotPasswordRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return Failure("Email is required.");
        }

        var admin = await _adminRepository
            .GetByEmailAsync(request.Email.Trim());

        // Do not reveal whether email exists
        if (admin == null || !admin.IsActive)
        {
            return new AuthResponse
            {
                Success = true,
                Message = "If the registered email exists, an OTP has been sent."
            };
        }

        var now = DateTime.UtcNow;

        // Check 24-hour cooldown
        if (admin.OtpBlockedUntil.HasValue &&
            admin.OtpBlockedUntil.Value > now)
        {
            var remaining = admin.OtpBlockedUntil.Value - now;

            int hours = (int)Math.Ceiling(remaining.TotalHours);

            return Failure(
                $"You have reached the maximum of 5 OTP requests. " +
                $"Please try again after {hours} hour(s)."
            );
        }

        // Reset resend counter after cooldown expires
        if (admin.OtpBlockedUntil.HasValue &&
            admin.OtpBlockedUntil.Value <= now)
        {
            admin.OtpRequestCount = 0;
            admin.OtpBlockedUntil = null;
        }

        if (admin.OtpRequestCount >= MaxOtpRequests)
        {
            admin.OtpBlockedUntil = now.AddHours(OtpCooldownHours);
            admin.UpdatedAt = now;

            await _adminRepository.UpdateAsync(admin);

            return Failure(
                "You have reached the maximum of 5 OTP requests. Please try again after 24 hours."
            );
        }

        // Generate six-digit OTP
        var otp = RandomNumberGenerator
            .GetInt32(100000, 1000000)
            .ToString();

        // Send email before consuming a request
        try
        {
            await _emailService.SendOtpAsync(admin.Email, otp);
        }
        catch
        {
            // Do not count an unsuccessful email delivery
            throw;
        }

        // Store OTP only after successful email sending
        admin.OtpHash = HashOtp(otp);
        admin.OtpExpiry = now.AddMinutes(5);

        // Clear previous reset session
        admin.ResetTokenHash = null;
        admin.ResetTokenExpiry = null;

        // New OTP gives three fresh verification attempts
        admin.OtpFailedAttempts = 0;
        admin.OtpVerificationBlocked = false;

        // Count successful OTP sends
        admin.OtpRequestCount++;

        // Start cooldown after fifth successful send
        if (admin.OtpRequestCount >= MaxOtpRequests)
        {
            admin.OtpBlockedUntil = now.AddHours(OtpCooldownHours);
        }

        admin.UpdatedAt = now;

        await _adminRepository.UpdateAsync(admin);

        return new AuthResponse
        {
            Success = true,
            Message = admin.OtpRequestCount >= MaxOtpRequests
                ? "OTP sent successfully. You have reached the maximum of 5 OTP requests. Further requests are blocked for 24 hours."
                : "OTP sent successfully to your registered email."
        };
    }

    // ==========================================
    // 3. VERIFY OTP
    // ==========================================

    public async Task<AuthResponse> VerifyOtpAsync(
        VerifyOtpRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Otp))
        {
            return Failure("Email and OTP are required.");
        }

        var admin = await _adminRepository
            .GetByEmailAsync(request.Email.Trim());

        if (admin == null || !admin.IsActive)
        {
            return Failure("Invalid or expired OTP.");
        }

        // Check verification attempt limit
        if (admin.OtpVerificationBlocked ||
            admin.OtpFailedAttempts >= MaxOtpVerificationAttempts)
        {
            return Failure(
                "Maximum of 3 incorrect OTP attempts reached. Please request a new OTP."
            );
        }

        if (string.IsNullOrEmpty(admin.OtpHash) ||
            !admin.OtpExpiry.HasValue ||
            admin.OtpExpiry.Value <= DateTime.UtcNow)
        {
            return Failure("OTP has expired. Please request a new OTP.");
        }

        var enteredOtpHash = HashOtp(request.Otp);

        if (!SecureEquals(admin.OtpHash, enteredOtpHash))
        {
            admin.OtpFailedAttempts++;

            if (admin.OtpFailedAttempts >= MaxOtpVerificationAttempts)
            {
                admin.OtpVerificationBlocked = true;
                admin.OtpHash = null;
                admin.OtpExpiry = null;
            }

            admin.UpdatedAt = DateTime.UtcNow;

            await _adminRepository.UpdateAsync(admin);

            if (admin.OtpVerificationBlocked)
            {
                return Failure(
                    "Maximum of 3 incorrect OTP attempts reached. Please request a new OTP."
                );
            }

            int remaining =
                MaxOtpVerificationAttempts - admin.OtpFailedAttempts;

            return Failure(
                $"Invalid OTP. You have {remaining} attempt(s) remaining."
            );
        }

        // Correct OTP: generate temporary reset token
        var resetToken = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(32)
        );

        admin.ResetTokenHash =
            _jwtService.HashToken(resetToken);

        admin.ResetTokenExpiry =
            DateTime.UtcNow.AddMinutes(10);

        // OTP can only be used once
        admin.OtpHash = null;
        admin.OtpExpiry = null;

        // Clear verification attempts
        admin.OtpFailedAttempts = 0;
        admin.OtpVerificationBlocked = false;

        admin.UpdatedAt = DateTime.UtcNow;

        await _adminRepository.UpdateAsync(admin);

        return new AuthResponse
        {
            Success = true,
            Message = "OTP verified successfully.",
            ResetToken = resetToken
        };
    }

    // ==========================================
    // 4. RESET PASSWORD
    // ==========================================

    public async Task<AuthResponse> ResetPasswordAsync(
        ResetPasswordRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.ResetToken))
        {
            return Failure("Email and reset token are required.");
        }

        if (string.IsNullOrWhiteSpace(request.NewPassword) ||
            request.NewPassword.Length < 8 ||
            request.NewPassword.Length > 128 ||
            !Regex.IsMatch(
                request.NewPassword,
                @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]).{8,128}$"))
        {
            return Failure(
                "Password must contain at least 8 characters, including uppercase, lowercase, number and special character."
            );
        }

        if (request.NewPassword != request.ConfirmPassword)
        {
            return Failure("Passwords do not match.");
        }

        var admin = await _adminRepository
            .GetByEmailAsync(request.Email.Trim());

        if (admin == null || !admin.IsActive)
        {
            return Failure("Invalid or expired reset session.");
        }

        if (string.IsNullOrEmpty(admin.ResetTokenHash) ||
            !admin.ResetTokenExpiry.HasValue ||
            admin.ResetTokenExpiry.Value <= DateTime.UtcNow)
        {
            return Failure("Reset session expired. Please verify OTP again.");
        }

        var enteredTokenHash =
            _jwtService.HashToken(request.ResetToken);

        if (!SecureEquals(
            admin.ResetTokenHash,
            enteredTokenHash))
        {
            return Failure("Invalid reset token.");
        }

        // Hash new password
        admin.PasswordHash =
            BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

        // Clear OTP
        admin.OtpHash = null;
        admin.OtpExpiry = null;
        admin.OtpFailedAttempts = 0;
        admin.OtpVerificationBlocked = false;

        // Clear reset token
        admin.ResetTokenHash = null;
        admin.ResetTokenExpiry = null;

        // Revoke existing refresh token
        admin.RefreshTokenHash = null;
        admin.RefreshTokenExpiry = null;

        // Revoke existing access tokens
        admin.AccessTokenVersion++;

        admin.FailedLoginAttempts = 0;
        admin.LockoutUntil = null;

        admin.UpdatedAt = DateTime.UtcNow;

        await _adminRepository.UpdateAsync(admin);

        return new AuthResponse
        {
            Success = true,
            Message = "Password reset successfully."
        };
    }

    // ==========================================
    // 5. REFRESH ACCESS TOKEN
    // ==========================================

    public async Task<AuthResponse> RefreshTokenAsync(
        string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return Failure("Refresh token is required.");
        }

        var tokenHash =
            _jwtService.HashToken(refreshToken);

        var admin =
            await GetAdminByRefreshTokenAsync(tokenHash);

        if (admin == null ||
            !admin.IsActive ||
            string.IsNullOrEmpty(admin.RefreshTokenHash) ||
            !SecureEquals(admin.RefreshTokenHash, tokenHash) ||
            !admin.RefreshTokenExpiry.HasValue ||
            admin.RefreshTokenExpiry.Value <= DateTime.UtcNow)
        {
            return Failure("Invalid or expired refresh token.");
        }

        // Rotate refresh token
        var newRefreshToken =
            _jwtService.GenerateRefreshToken();

        var newAccessToken =
            _jwtService.GenerateAccessToken(admin);

        admin.RefreshTokenHash =
            _jwtService.HashToken(newRefreshToken);

        admin.RefreshTokenExpiry =
            DateTime.UtcNow.AddDays(7);

        admin.UpdatedAt = DateTime.UtcNow;

        await _adminRepository.UpdateAsync(admin);

        return new AuthResponse
        {
            Success = true,
            Message = "Token refreshed successfully.",
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            AccessTokenExpiry = _jwtService.GetAccessTokenExpiry()
        };
    }

    // ==========================================
    // 6. LOGOUT
    // ==========================================

    public async Task<AuthResponse> LogoutAsync(
        string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return Failure("Refresh token is required.");
        }

        var tokenHash =
            _jwtService.HashToken(refreshToken);

        var admin =
            await GetAdminByRefreshTokenAsync(tokenHash);

        if (admin == null ||
            string.IsNullOrEmpty(admin.RefreshTokenHash) ||
            !SecureEquals(admin.RefreshTokenHash, tokenHash))
        {
            return Failure("Invalid refresh token.");
        }

        admin.RefreshTokenHash = null;
        admin.RefreshTokenExpiry = null;

        admin.AccessTokenVersion++;

        admin.UpdatedAt = DateTime.UtcNow;

        await _adminRepository.UpdateAsync(admin);

        return new AuthResponse
        {
            Success = true,
            Message = "Logged out successfully."
        };
    }

    // ==========================================
    // HELPER METHODS
    // ==========================================

    private string HashOtp(string otp)
    {
        var secret =
            _configuration["Security:OtpHashKey"]
            ?? throw new InvalidOperationException(
                "OTP hash key is not configured."
            );

        var key = Encoding.UTF8.GetBytes(secret);

        var hash = HMACSHA256.HashData(
            key,
            Encoding.UTF8.GetBytes(otp)
        );

        return Convert.ToBase64String(hash);
    }

    private static bool SecureEquals(
        string first,
        string second)
    {
        var firstBytes = Encoding.UTF8.GetBytes(first);
        var secondBytes = Encoding.UTF8.GetBytes(second);

        return firstBytes.Length == secondBytes.Length &&
            CryptographicOperations.FixedTimeEquals(
                firstBytes,
                secondBytes
            );
    }

    private async Task<AdminUser?> GetAdminByRefreshTokenAsync(
        string tokenHash)
    {
        return await _adminRepository
            .GetByRefreshTokenHashAsync(tokenHash);
    }

    private static AuthResponse Failure(string message)
    {
        return new AuthResponse
        {
            Success = false,
            Message = message
        };
    }
}
