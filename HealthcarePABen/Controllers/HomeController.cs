
using HomeService.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HomeService.API.Controllers;

[ApiController]
[Route("api/home")]
public class HomeController : ControllerBase
{
    private readonly IPABenHomeService _homeService;

    public HomeController(IPABenHomeService homeService)
    {
        _homeService = homeService;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetHomeSummary(
        [FromQuery] string memberId)
    {
        if (string.IsNullOrWhiteSpace(memberId))
        {
            return BadRequest(new
            {
                message = "Member ID is required."
            });
        }

        var result = await _homeService.GetHomeSummaryAsync(memberId);

        if (result == null)
        {
            return NotFound(new
            {
                message = "Active admin record not found."
            });
        }

        return Ok(result);
    }
}
