using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using PAHub.Application.Interfaces;

using PAHub.Infrastructure.Persistence;
using PAHub.Infrastructure.Persistence.Repositories;
using PAHub.Infrastructure.Services;

namespace PAHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<PAHubDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IAdminRepository, AdminRepository>();

        services.AddScoped<IJwtService, JwtService>();

        services.AddScoped<IEmailService, EmailService>();

        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}