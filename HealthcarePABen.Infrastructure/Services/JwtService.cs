
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

using PAHub.Application.Interfaces;
using PAHub.Domain.Entities;

namespace PAHub.Infrastructure.Services;

public class JwtService : IJwtService
{
    private readonly IConfiguration _configuration;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateAccessToken(AdminUser admin)
    {
        var jwt = _configuration.GetSection("Jwt");

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwt["Key"]!));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                admin.AdminId.ToString()),

            new Claim(
                ClaimTypes.Name,
                admin.Username),

            new Claim(
                ClaimTypes.Email,
                admin.Email),

            new Claim(
                "LoginId",
                admin.LoginId),

            new Claim(
                "MemberId",
                admin.MemberId),

            new Claim(
                ClaimTypes.Role,
                admin.Role ?? "Admin"),

            new Claim(
                "token_version",
                admin.AccessTokenVersion.ToString()),

            new Claim(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: GetAccessTokenExpiry(),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);

        return Convert.ToBase64String(randomBytes);
    }

    public string HashToken(string token)
    {
        var bytes = SHA256.HashData(
            Encoding.UTF8.GetBytes(token));

        return Convert.ToBase64String(bytes);
    }

    public DateTime GetAccessTokenExpiry()
    {
        var minutes = int.Parse(
            _configuration["Jwt:AccessTokenMinutes"] ?? "15");

        return DateTime.UtcNow.AddMinutes(minutes);
    }
}
