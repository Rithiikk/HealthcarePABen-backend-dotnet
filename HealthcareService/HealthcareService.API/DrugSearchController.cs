using HealthcareService.Application;
using Microsoft.AspNetCore.Mvc;

namespace HealthcareService.API;

[ApiController]
[Route("api/healthcare-service")]
public sealed class DrugSearchController(IDrugSearch search) : ControllerBase
{
    [HttpPost("search")]
    [ProducesResponseType<DrugSearchResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<DrugSearchResponse>> Search(
        [FromBody] DrugSearchRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await search.SearchAsync(request, cancellationToken));
        }
        catch (DrugSearchUnavailableException exception)
        {
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: exception.Message);
        }
    }
}
