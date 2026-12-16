
using PAHub.Domain.Entities;

namespace PAHub.Application.Interfaces;

public interface IAdminRepository
{
    Task<AdminUser?> GetByRefreshTokenHashAsync(string tokenHash);

    Task<AdminUser?> GetByUsernameAsync(string username);

    Task<AdminUser?> GetByEmailAsync(string email);

    Task<AdminUser?> GetByIdAsync(int id);

    Task UpdateAsync(AdminUser admin);
}
