
using EOCService.Application.DTOs;
using EOCService.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EOCService.API.Controllers;

[ApiController]
[Route("api/eoc")]
public class EocController : ControllerBase
{
    private readonly IEocService _eocService;

    public EocController(IEocService eocService)
    {
        _eocService = eocService;
    }

    // GET: api/eoc/search/by-id/{eocNumber}
    [HttpGet("search/by-id/{eocNumber}")]
    public async Task<IActionResult> SearchByEocNumber(
        [FromRoute] string eocNumber)
    {
        if (string.IsNullOrWhiteSpace(eocNumber))
            return BadRequest("EOC number is required.");

        try
        {
            var result = await _eocService.SearchByEocNumberAsync(eocNumber);

            if (result == null || result.Count == 0)
                return NotFound("No EOC record found.");

            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new
                {
                    Message = "An error occurred while searching for the EOC.",
                    Error = ex.Message
                });
        }
    }

    // GET: api/eoc/search?memberId=...
    // GET: api/eoc/search?mbiHicn=...
    // GET: api/eoc/search?dob=...&lastName=...
    // GET: api/eoc/search?firstName=...&lastName=...
    [HttpGet("search")]
    public async Task<IActionResult> SearchByPatient(
        [FromQuery] string? memberId,
        [FromQuery] string? mbiHicn,
        [FromQuery] DateTime? dob,
        [FromQuery] string? lastName,
        [FromQuery] string? firstName)
    {
        bool byMemberId = !string.IsNullOrWhiteSpace(memberId);

        bool byMbiHicn = !string.IsNullOrWhiteSpace(mbiHicn);

        bool byDobAndLastName =
            dob.HasValue &&
            !string.IsNullOrWhiteSpace(lastName);

        bool byFirstAndLastName =
            !string.IsNullOrWhiteSpace(firstName) &&
            !string.IsNullOrWhiteSpace(lastName);

        int selectedModes =
            (byMemberId ? 1 : 0) +
            (byMbiHicn ? 1 : 0) +
            (byDobAndLastName ? 1 : 0) +
            (byFirstAndLastName ? 1 : 0);

        if (selectedModes != 1)
        {
            return BadRequest(
                "Provide exactly one search mode: MemberId, MbiHicn, DOB with LastName, or FirstName with LastName.");
        }

        try
        {
            var result = await _eocService.SearchByPatientAsync(
                memberId,
                mbiHicn,
                dob,
                lastName,
                firstName);

            if (result == null || result.Count == 0)
                return NotFound("No EOC records found for the patient.");

            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new
                {
                    Message = "An error occurred while searching for the patient.",
                    Error = ex.Message
                });
        }
    }

    // GET: api/eoc/search/clients
    // Optional filters: client, groupNumber, planCode
    [HttpGet("search/clients")]
    public async Task<IActionResult> SearchByClient(
        [FromQuery] string? client,
        [FromQuery] string? groupNumber,
        [FromQuery] string? planCode)
    {
        try
        {
            var result = await _eocService.SearchByClientAsync(
                client,
                groupNumber,
                planCode);

            if (result == null || result.Count == 0)
                return NotFound("No EOC records found for the client.");

            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new
                {
                    Message = "An error occurred while searching for the client.",
                    Error = ex.Message
                });
        }
    }

    // GET: api/eoc/search-by-prescriber
    [HttpGet("search-by-prescriber")]
    public async Task<IActionResult> SearchByPrescriber(
        [FromQuery] EocPrescriberSearchRequest request)
    {
        if (request.StartDateFrom.HasValue &&
            request.StartDateTo.HasValue &&
            request.StartDateFrom > request.StartDateTo)
        {
            return BadRequest(
                "StartDateFrom cannot be later than StartDateTo.");
        }

        try
        {
            var result = await _eocService.SearchByPrescriberAsync(request);

            if (result == null || result.Count == 0)
                return NotFound("No prescriber records found.");

            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new
                {
                    Message = "An error occurred while searching for the prescriber.",
                    Error = ex.Message
                });
        }
    }
}
