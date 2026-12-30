using EOCService.Application.DTOs;

namespace EOCService.Application.Interfaces;

public interface IEocRepository
{
    Task<List<EocDetailsDto>> SearchByEocNumberAsync(string eocNumber);

    Task<List<EocPatientSearchDto>> SearchByPatientAsync(
        string? memberId,
        string? mbiHicn,
        DateTime? dob,
        string? lastName,
        string? firstName);

    Task<List<EocClientSearchDto>> SearchByClientAsync(
        string? client,
        string? groupNumber,
        string? planCode);

    Task<List<EocPrescriberSearchDto>> SearchByPrescriberAsync(
        EocPrescriberSearchRequest request);
}