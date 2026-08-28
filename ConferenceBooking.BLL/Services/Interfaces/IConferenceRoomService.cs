using ConferenceBooking.DAL.DTOs.Booking;
using ConferenceBooking.DAL.DTOs.ConferenceRoom;

namespace ConferenceBooking.BLL.Services.Interfaces;

public interface IConferenceRoomService
{
    Task<ConferenceRoomResponseDto> CreateAsync(
        CreateConferenceRoomRequestDto dto);

    Task UpdateAsync(
        Guid id,
        UpdateConferenceRoomRequestDto dto);

    Task DeleteAsync(Guid id);

    Task<ConferenceRoomResponseDto?> GetByIdAsync(Guid id);

    Task<List<ConferenceRoomResponseDto>> GetAllAsync();

    Task<List<ConferenceRoomResponseDto>> GetAvailableAsync(
        SearchAvailableConferenceRoomsRequestDto dto);
}
