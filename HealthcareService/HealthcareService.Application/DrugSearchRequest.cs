using System.ComponentModel.DataAnnotations;

namespace HealthcareService.Application;

public sealed class DrugSearchRequest
{
    [Required(ErrorMessage = "Healthcare Service Name is required.")]
    [StringLength(255, MinimumLength = 4,
        ErrorMessage = "Healthcare Service Name must contain between 4 and 255 characters.")]
    public string HealthcareServiceName { get; init => field = Normalize(value); } = string.Empty;

    [Required(ErrorMessage = "NDC is required.")]
    [MaxLength(20)]
    public string Ndc { get; init => field = Normalize(value); } = string.Empty;

    [Required(ErrorMessage = "GCN is required.")]
    [MaxLength(50)]
    public string Gcn { get; init => field = Normalize(value); } = string.Empty;

    [Required(ErrorMessage = "GCN SeqNo is required.")]
    [MaxLength(50)]
    public string GcnSeqNo { get; init => field = Normalize(value); } = string.Empty;

    [Required(ErrorMessage = "GPI is required.")]
    [MaxLength(50)]
    public string Gpi { get; init => field = Normalize(value); } = string.Empty;

    [Required(ErrorMessage = "HCPCS/CPT Code is required.")]
    [MaxLength(50)]
    public string HcpcsCptCode { get; init => field = Normalize(value); } = string.Empty;

    public bool DispenseAsWritten { get; init; }
    public bool IncludeRepackagedNdcs { get; init; }

    [Range(1, int.MaxValue / 100)]
    public int PageNumber { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 25;

    private static string Normalize(string? value) => value?.Trim() ?? string.Empty;
}
