
using PAHub.Domain.Entities;

namespace PAHub.Application.Interfaces;

public interface IAdminRepository
{
    Task<AdminUser?> GetByLoginIdAsync(string loginId);

    Task<AdminUser?> GetByEmailAsync(string email);

    Task<AdminUser?> GetByRefreshTokenHashAsync(string tokenHash);

    Task<AdminUser?> GetByIdAsync(int adminId);

    Task UpdateAsync(AdminUser admin);
}
