using ConferenceBooking.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(
        IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("revenue")]
    public async Task<IActionResult> Revenue()
    {
        return Ok(
            await _reportService.GetRevenueReportAsync());
    }

    [HttpGet("popular-conference-rooms")]
    public async Task<IActionResult> PopularConferenceRooms()
    {
        return Ok(
            await _reportService
                .GetPopularConferenceRoomsAsync());
    }

    [HttpGet("popular-services")]
    public async Task<IActionResult> PopularServices()
    {
        return Ok(
            await _reportService
                .GetPopularServicesAsync());
    }
}