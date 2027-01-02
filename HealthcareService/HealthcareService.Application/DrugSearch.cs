using HealthcareService.Domain;

namespace HealthcareService.Application;

public interface IDrugSearch
{
    Task<DrugSearchResponse> SearchAsync(DrugSearchRequest request, CancellationToken cancellationToken);
}

public sealed record DrugSearchResponse(
    IReadOnlyList<DrugSearchResult> Items,
    int PageNumber,
    int PageSize,
    bool HasMore,
    bool DispenseAsWritten,
    bool IncludeRepackagedNdcs)
{
    public static DrugSearchResponse FromPage(IReadOnlyList<DrugSearchResult> rows, DrugSearchRequest request)
    {
        var hasMore = rows.Count > request.PageSize;
        return new DrugSearchResponse(hasMore ? rows.Take(request.PageSize).ToArray() : rows,
            request.PageNumber, request.PageSize, hasMore, request.DispenseAsWritten, request.IncludeRepackagedNdcs);
    }
}

public sealed class DrugSearchUnavailableException(Exception? innerException = null)
    : Exception("The healthcare service catalog is unavailable.", innerException);
