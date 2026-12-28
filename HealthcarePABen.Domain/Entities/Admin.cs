
namespace HomeService.Domain.Entities;

public class Admin
{
    public int AdminId { get; set; }

    public string MemberId { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public string RoleName { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime? LastLoginAt { get; set; }
}
