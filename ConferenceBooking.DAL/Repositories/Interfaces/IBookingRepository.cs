using ConferenceBooking.DAL.Entities;

namespace ConferenceBooking.DAL.Repositories.Interfaces;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(Guid id);

    Task<List<Booking>> GetAllAsync();

    Task AddAsync(Booking booking);

    Task UpdateAsync(Booking booking);

    Task DeleteAsync(Booking booking);

    Task<bool> HasOverlappingBookingAsync(
        Guid conferenceRoomId,
        DateTime startTime,
        DateTime endTime);
}