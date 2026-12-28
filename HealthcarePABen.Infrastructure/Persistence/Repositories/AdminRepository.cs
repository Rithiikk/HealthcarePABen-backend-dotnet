
using Microsoft.EntityFrameworkCore;
using PAHub.Application.Interfaces;
using PAHub.Domain.Entities;
using PAHub.Infrastructure.Persistence;

namespace PAHub.Infrastructure.Persistence.Repositories;

public class AdminRepository : IAdminRepository
{
    private readonly PAHubDbContext _context;

    public AdminRepository(PAHubDbContext context)
    {
        _context = context;
    }

    // Get admin by LoginId
    public async Task<AdminUser?> GetByLoginIdAsync(string loginId)
    {
        return await _context.AdminUsers
            .FirstOrDefaultAsync(x => x.LoginId == loginId);
    }

    // Get admin by Email
    public async Task<AdminUser?> GetByEmailAsync(string email)
    {
        return await _context.AdminUsers
            .FirstOrDefaultAsync(x => x.Email == email);
    }

    // Get admin by Refresh Token Hash
    public async Task<AdminUser?> GetByRefreshTokenHashAsync(
        string tokenHash)
    {
        return await _context.AdminUsers
            .FirstOrDefaultAsync(x =>
                x.RefreshTokenHash == tokenHash);
    }

    // Get admin by AdminId
    public async Task<AdminUser?> GetByIdAsync(int adminId)
    {
        return await _context.AdminUsers
            .FirstOrDefaultAsync(x => x.AdminId == adminId);
    }

    // Update admin details
    public async Task UpdateAsync(AdminUser admin)
    {
        _context.AdminUsers.Update(admin);

        await _context.SaveChangesAsync();
    }
}
