using EOCService.Application.DTOs;
using EOCService.Application.Interfaces;

namespace EOCService.Application.Services;

public class EocService : IEocService
{
    private readonly IEocRepository _repository;

    public EocService(IEocRepository repository)
    {
        _repository = repository;
    }

    public Task<List<EocDetailsDto>> SearchByEocNumberAsync(string eocNumber)
    {
        return _repository.SearchByEocNumberAsync(eocNumber);
    }

    public Task<List<EocPatientSearchDto>> SearchByPatientAsync(
        string? memberId,
        string? mbiHicn,
        DateTime? dob,
        string? lastName,
        string? firstName)
    {
        return _repository.SearchByPatientAsync(
            memberId, mbiHicn, dob, lastName, firstName);
    }

    public Task<List<EocClientSearchDto>> SearchByClientAsync(
        string? client,
        string? groupNumber,
        string? planCode)
    {
        return _repository.SearchByClientAsync(client, groupNumber, planCode);
    }

    public Task<List<EocPrescriberSearchDto>> SearchByPrescriberAsync(
        EocPrescriberSearchRequest request)
    {
        return _repository.SearchByPrescriberAsync(request);
    }
}