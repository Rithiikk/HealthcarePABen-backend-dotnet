
using HomeService.Application.Interfaces;
using HomeService.Domain.Entities;
using HomeService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HomeService.Infrastructure.Repositories;

public class AdminRepository : IAdminRepository
{
    private readonly HomeDbContext _context;

    public AdminRepository(HomeDbContext context)
    {
        _context = context;
    }

    public async Task<Admin?> GetActiveAdminByMemberIdAsync(string memberId)
    {
        return await _context.Admins
            .AsNoTracking()
            .FirstOrDefaultAsync(admin =>
                admin.MemberId == memberId &&
                admin.IsActive);
    }
}
