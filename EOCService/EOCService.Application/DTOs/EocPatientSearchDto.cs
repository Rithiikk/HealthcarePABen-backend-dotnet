namespace EOCService.Application.DTOs;

public class EocPatientSearchDto
{
    public string? EocId { get; set; }
    public string? PatientName { get; set; }
    public DateTime? Dob { get; set; }
    public string? MemberId { get; set; }
    public string? DrugServiceName { get; set; }
    public string? ProductName { get; set; }
    public string? PrescriberName { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? MbiHicn { get; set; }
    public string? Client { get; set; }
    public string? PlanCode { get; set; }
    public string? EligibilityStatus { get; set; }
}