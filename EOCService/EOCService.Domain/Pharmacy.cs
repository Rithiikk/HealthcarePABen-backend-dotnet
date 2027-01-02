namespace EOCService.Domain;

public sealed class Pharmacy
{
    public string? PharmacyId { get; init; }
    public string? Npi { get; init; }
    public string? PharmacyName { get; init; }
    public string? PhoneNumber { get; init; }
    public string? FaxNumber { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? ZipCode { get; init; }
}
