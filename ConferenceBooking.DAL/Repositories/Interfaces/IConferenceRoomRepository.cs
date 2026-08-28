using ConferenceBooking.DAL.Entities;

namespace ConferenceBooking.DAL.Repositories.Interfaces;

public interface IConferenceRoomRepository
{
    Task<ConferenceRoom?> GetByIdAsync(Guid id);

    Task<List<ConferenceRoom>> GetAllAsync();

    Task<List<ConferenceRoom>> GetAvailableAsync(
        DateTime startTime,
        DateTime endTime,
        int requiredCapacity);

    Task AddAsync(ConferenceRoom room);

    Task UpdateAsync(ConferenceRoom room);

    Task DeleteAsync(ConferenceRoom room);
}
