namespace EOCService.Application.DTOs;

public class EocPrescriberSearchDto
{
    public string? PrescriberId { get; set; }
    public string? DeaNumber { get; set; }
    public string? NpiNumber { get; set; }
    public string? StateLicenseId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Gender { get; set; }
    public string? Tin { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string? PhoneNumber { get; set; }
    public string? FaxNumber { get; set; }
    public DateTime? StartDate { get; set; }
}