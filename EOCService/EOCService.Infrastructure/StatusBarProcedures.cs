namespace EOCService.Infrastructure;

public sealed class StatusBarProcedures
{
    public required string GetEocDetails { get; init; }
    public required string GetPatientDetails { get; init; }
    public required string GetHcsDetails { get; init; }
    public required string GetPharmacyDetails { get; init; }
    public required string GetPrescriberDetails { get; init; }
}
