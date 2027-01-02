namespace EOCService.Domain;

public sealed class Patient
{
    public int PatientId { get; init; }
    public string? MemberId { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public DateOnly? Dob { get; init; }
    public string? Gender { get; init; }
    public string? Address { get; init; }
    public string? Country { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? ZipCode { get; init; }
    public DateOnly? DateOfService { get; init; }
    public string? MobileNumber { get; init; }
    public string? Email { get; init; }
}
