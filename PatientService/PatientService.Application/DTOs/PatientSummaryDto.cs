
namespace PatientService.Application.PatientDetails.DTOs;

public class PatientSummaryDto
{
    // Patient details
    public int PatientId { get; set; }
    public string MemberId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string? Gender { get; set; }
    public DateTime? Dob { get; set; }

    // Insurance details
    public int? InsuranceId { get; set; }
    public string? PersonNumber { get; set; }
    public string? PlanName { get; set; }
    public string? GroupNumber { get; set; }
    public bool? PFFSStatus { get; set; }
    public DateTime? EligibilityEffectiveDate { get; set; }
    public DateTime? EligibilityEndDate { get; set; }
    public string? PBPId { get; set; }
    public bool? Grandfathered { get; set; }
    public bool? ERISA { get; set; }
    public int? GroupSize { get; set; }
    public string? Article { get; set; }
    public string? PlanRenewalMonth { get; set; }
    public string? Client { get; set; }
    public string? SoldInState { get; set; }
    public string? LegalEntity { get; set; }
    public string? ClientType { get; set; }
    public string? PlanType { get; set; }
    public string? GroupType { get; set; }
    public string? Source { get; set; }
    public string? FormularyCoverageCode { get; set; }
    public string? AltMemberId { get; set; }
    public string? SPD { get; set; }
    public string? MedicareBeneficiaryId { get; set; }
    public bool? SendToMemberPortal { get; set; }
    public string? Formulary { get; set; }

    // Patient contact details
    public string? PatientAddress { get; set; }
    public string? PatientCountry { get; set; }
    public string? PatientCity { get; set; }
    public string? PatientState { get; set; }
    public string? PatientZipCode { get; set; }
    public string? PatientEmail { get; set; }
    public string? PatientMobilePhone { get; set; }
    public string? PatientHomePhone { get; set; }
    public string? PatientWorkPhone { get; set; }
    public string? PatientFax { get; set; }

    // AOR details
    public int? AorId { get; set; }
    public string? RepresentativeName { get; set; }
    public string? RepresentativeType { get; set; }
    public DateTime? DateAppointed { get; set; }
    public string? RepresentativeFormReceived { get; set; }
    public string? RepresentativeAddress { get; set; }
    public DateTime? AorSignDate { get; set; }
    public DateTime? MemberSignDate { get; set; }
    public string? RepresentativeEmail { get; set; }
    public string? RepresentativeMobilePhone { get; set; }
    public string? RepresentativeHomePhone { get; set; }

    // Cardholder details
    public string? MemberPrimaryCardholderName { get; set; }
    public bool? IsPrimaryCardholder { get; set; }
}
