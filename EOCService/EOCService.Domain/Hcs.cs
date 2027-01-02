namespace EOCService.Domain;

public sealed class Hcs
{
    public string? HcsId { get; init; }
    public string? DrugNdcId { get; init; }
    public string? DrugName { get; init; }
    public string? HcpcsOrCptCode { get; init; }
    public string? Product { get; init; }
}
