namespace HealthcareService.Domain;

public sealed record DrugSearchResult
{
    public required string DrugId { get; init; }
    public required string DrugNdcId { get; init; }
    public string? DrugCodeId { get; init; }
    public string? HcsId { get; init; }
    public string? Product { get; init; }
    public required string HealthcareServiceName { get; init; }
    public required string DrugName { get; init; }
    public string? Strength { get; init; }
    public string? DrugClassName { get; init; }
    public string? DosageFormName { get; init; }
    public required string Ndc { get; init; }
    public int? CasePack { get; init; }
    public string? PackageSize { get; init; }
    public string? PackageDescription { get; init; }
    public string? NdcStatus { get; init; }
    public DateOnly? ObsoleteDate { get; init; }
    public bool? IsRepackaged { get; init; }
    public string? Gcn { get; init; }
    public string? GcnSeqNo { get; init; }
    public string? Gpi { get; init; }
    public string? HcpcsOrCptCode { get; init; }
    public string? HcpcsCode { get; init; }
    public string? CptCode { get; init; }
    public string? CodeStatus { get; init; }
    public DateOnly? ActiveDate { get; init; }
    public DateOnly? InactiveDate { get; init; }
}
