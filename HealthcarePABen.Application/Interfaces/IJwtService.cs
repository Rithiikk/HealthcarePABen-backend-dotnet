using PAHub.Domain.Entities;

namespace PAHub.Application.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(AdminUser admin);

    string GenerateRefreshToken();

    string HashToken(string token);

    DateTime GetAccessTokenExpiry();
}