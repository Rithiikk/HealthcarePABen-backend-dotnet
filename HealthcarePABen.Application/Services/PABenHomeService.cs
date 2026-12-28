
using HealthcarePABen.Application.DTOs;
using HomeService.Application.DTOs;
using HomeService.Application.Interfaces;

namespace HomeService.Application.Services;

public class PABenHomeService : IPABenHomeService
{
    private readonly IAdminRepository _adminRepository;

    public PABenHomeService(IAdminRepository adminRepository)
    {
        _adminRepository = adminRepository;
    }

    public async Task<HomeSummaryDto?> GetHomeSummaryAsync(string memberId)
    {
        // Retrieve logged-in admin
        var admin = await _adminRepository
            .GetActiveAdminByMemberIdAsync(memberId);

        if (admin == null)
        {
            return null;
        }

        // Convert last login to Eastern Time
        DateTimeOffset? lastLoginEt = null;

        if (admin.LastLoginAt.HasValue)
        {
            var utcTime = new DateTimeOffset(
                DateTime.SpecifyKind(
                    admin.LastLoginAt.Value,
                    DateTimeKind.Utc));

            var easternTimeZone =
                TimeZoneInfo.FindSystemTimeZoneById(
                    "Eastern Standard Time");

            lastLoginEt = TimeZoneInfo.ConvertTime(
                utcTime,
                easternTimeZone);
        }

        // Prepare Home page response
        return new HomeSummaryDto
        {
            DisplayName = admin.Username,
            AssignedRole = admin.RoleName,
            LastLoginAt = lastLoginEt,

            Navigation = new List<NavigationDto>
            {
                new() { Name = "Home", Route = "/home" },
                new() { Name = "Queue Manager", Route = "/queue-manager" },
                new() { Name = "Document Mgmt", Route = "/document-management" },
                new() { Name = "IRE Mgmt", Route = "/ire-management" },
                new() { Name = "Reports", Route = "/reports" },
                new() { Name = "Setup", Route = "/setup" },
                new() { Name = "My Recent EOCs", Route = "/my-recent-eocs" },
                new() { Name = "Support", Route = "/support" },
                new() { Name = "My Profile", Route = "/my-profile" }
            }
        };
    }
}
