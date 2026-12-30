
using PAHub.Application.DTOs;

namespace PAHub.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request);

    Task<AuthResponse> ForgotPasswordAsync(
        ForgotPasswordRequest request);

    Task<AuthResponse> VerifyOtpAsync(
        VerifyOtpRequest request);

    Task<AuthResponse> ResetPasswordAsync(
        ResetPasswordRequest request);

    Task<AuthResponse> RefreshTokenAsync(
        string refreshToken);

    Task<AuthResponse> LogoutAsync(
        string refreshToken);
}
