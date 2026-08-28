using ConferenceBooking.DAL.DTOs.Booking;

namespace ConferenceBooking.BLL.Services.Interfaces;

public interface IBookingService
{
    Task<BookingResponseDto> CreateAsync(
        CreateBookingRequestDto dto);

    Task<BookingResponseDto?> GetByIdAsync(Guid id);

    Task<List<BookingResponseDto>> GetAllAsync();

    Task DeleteAsync(Guid id);
}