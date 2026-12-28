
using HealthcarePABen.Application.DTOs;

namespace HomeService.Application.DTOs;

public class HomeSummaryDto
{
    public string DisplayName { get; set; } = string.Empty;

    public string AssignedRole { get; set; } = string.Empty;

    public DateTimeOffset? LastLoginAt { get; set; }

    public List<NavigationDto> Navigation { get; set; } = new();
}
