namespace EOCService.Domain;

public sealed class Eoc
{
    public int EocId { get; init; }
    public string? EocNumber { get; init; }
    public string? CreatedById { get; init; }
    public string? Requestor { get; init; }
    public string? MemberId { get; init; }
    public string? HcsId { get; init; }
    public string? PharmacyId { get; init; }
    public string? PrescriberId { get; init; }
    public string? ProviderId { get; init; }
    public string? Urgency { get; init; }
    public string? Description { get; init; }
    public decimal? Quantity { get; init; }
    public int? DaysSupply { get; init; }
    public string? Dosage { get; init; }
    public int? Unit { get; init; }
    public DateOnly? UntilDate { get; init; }
    public DateOnly? DateOfService { get; init; }
    public DateOnly? EndDateOfService { get; init; }
    public string? PatientResidencyCode { get; init; }
    public DateTime? CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public string? EocSource { get; init; }
    public string? BenefitType { get; init; }
}
