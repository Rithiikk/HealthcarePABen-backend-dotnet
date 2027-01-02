namespace EOCService.Domain;

public sealed class Prescriber
{
    public string? PrescriberId { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? Gender { get; init; }
    public string? Npi { get; init; }
    public string? Dea { get; init; }
    public string? Tin { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? ZipCode { get; init; }
    public string? PhoneNumber { get; init; }
    public string? FaxNumber { get; init; }
}
