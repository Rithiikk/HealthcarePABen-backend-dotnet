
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

    public async Task<AdminUser?> GetByUsernameAsync(string username)
    {
        return await _context.AdminUsers
            .FirstOrDefaultAsync(x =>
                x.Username == username ||
                x.Email == username);
    }

    public async Task<AdminUser?> GetByEmailAsync(string email)
    {
        return await _context.AdminUsers
            .FirstOrDefaultAsync(x => x.Email == email);
    }

    public async Task<AdminUser?> GetByRefreshTokenHashAsync(
        string tokenHash)
    {
        return await _context.AdminUsers
            .FirstOrDefaultAsync(x =>
                x.RefreshTokenHash == tokenHash);
    }

    public async Task<AdminUser?> GetByIdAsync(int id)
    {
        return await _context.AdminUsers
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task UpdateAsync(AdminUser admin)
    {
        _context.AdminUsers.Update(admin);

        await _context.SaveChangesAsync();
    }
}
