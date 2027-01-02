
using Microsoft.AspNetCore.Mvc;
using PatientService.Application.PatientDetails.Interfaces;

namespace PatientService.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PatientDetailsController : ControllerBase
{
    private readonly IPatientSummaryService _patientSummaryService;

    public PatientDetailsController(
        IPatientSummaryService patientSummaryService)
    {
        _patientSummaryService = patientSummaryService;
    }

    [HttpGet("{memberId}")]
    public async Task<IActionResult> GetPatientSummary(string memberId)
    {
        if (string.IsNullOrWhiteSpace(memberId))
        {
            return BadRequest("Member ID is required.");
        }

        var result = await _patientSummaryService
            .GetPatientSummaryAsync(memberId);

        if (result == null)
        {
            return NotFound($"Patient with Member ID '{memberId}' was not found.");
        }

        return Ok(result);
    }
}
