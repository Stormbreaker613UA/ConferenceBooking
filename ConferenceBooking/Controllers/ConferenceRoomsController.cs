using ConferenceBooking.BLL.Services.Interfaces;
using ConferenceBooking.DAL.DTOs.Booking;
using ConferenceBooking.DAL.DTOs.ConferenceRoom;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConferenceRoomsController : ControllerBase
{
    private readonly IConferenceRoomService _conferenceRoomService;

    public ConferenceRoomsController(
        IConferenceRoomService conferenceRoomService)
    {
        _conferenceRoomService = conferenceRoomService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(
            await _conferenceRoomService.GetAllAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var room =
            await _conferenceRoomService.GetByIdAsync(id);

        if (room is null)
        {
            return NotFound();
        }

        return Ok(room);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateConferenceRoomRequestDto dto)
    {
        var room =
            await _conferenceRoomService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = room.Id },
            room);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateConferenceRoomRequestDto dto)
    {
        await _conferenceRoomService.UpdateAsync(
            id,
            dto);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _conferenceRoomService.DeleteAsync(id);

        return NoContent();
    }

    [HttpPost("available")]
    public async Task<IActionResult> GetAvailableRooms(
        [FromBody] SearchAvailableConferenceRoomsRequestDto dto)
    {
        return Ok(
            await _conferenceRoomService
                .GetAvailableAsync(dto));
    }
}
