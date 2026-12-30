namespace EOCService.Application.DTOs;

public class EocDetailsDto
{
    public string? EocNumber { get; set; }
    public string? PatientName { get; set; }
    public DateTime? Dob { get; set; }
    public string? MemberId { get; set; }
    public string? Phone { get; set; }
    public string? DrugServiceName { get; set; }
    public string? ProductName { get; set; }
    public string? Outcome { get; set; }
    public string? OutcomePath { get; set; }
    public string? LegalEntity { get; set; }
    public string? CurrentEvent { get; set; }
    public string? AbortReason { get; set; }
    public string? Client { get; set; }
    public string? Group { get; set; }
    public string? Plan { get; set; }
    public string? EocSource { get; set; }
    public string? AppSource { get; set; }
    public DateTime? AuthorizationStartDate { get; set; }
    public DateTime? AuthorizationEndDate { get; set; }
    public DateTime? EventStartDate { get; set; }
    public DateTime? EventEndDate { get; set; }
    public DateTime? RequestDate { get; set; }
    public string? Prescriber { get; set; }
    public string? Npi { get; set; }
    public string? Urgency { get; set; }
    public string? ExternalAuthId { get; set; }
    public string? HeldBy { get; set; }
    public string? BenefitType { get; set; }
}