using ConferenceBooking.DAL.DbContexts;
using ConferenceBooking.DAL.Entities;
using ConferenceBooking.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConferenceBooking.DAL.Repositories.Implementations;

public class ConferenceRoomRepository : IConferenceRoomRepository
{
    private readonly ConferenceBookingDbContext _dbContext;

    public ConferenceRoomRepository(ConferenceBookingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ConferenceRoom?> GetByIdAsync(Guid id)
    {
        return await _dbContext.ConferenceRooms
            .Include(x => x.ConferenceRoomServices)
            .ThenInclude(x => x.Service)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<ConferenceRoom>> GetAllAsync()
    {
        return await _dbContext.ConferenceRooms.ToListAsync();
    }

    public async Task<List<ConferenceRoom>> GetAvailableAsync(
        DateTime startTime,
        DateTime endTime,
        int requiredCapacity)
    {
        return await _dbContext.ConferenceRooms
            .Where(x => x.Capacity >= requiredCapacity)
            .Where(x => !x.Bookings.Any(b =>
                startTime < b.EndTime &&
                endTime > b.StartTime))
            .ToListAsync();
    }

    public async Task AddAsync(ConferenceRoom room)
    {
        await _dbContext.ConferenceRooms.AddAsync(room);

        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(ConferenceRoom room)
    {
        _dbContext.ConferenceRooms.Update(room);

        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(ConferenceRoom room)
    {
        _dbContext.ConferenceRooms.Remove(room);

        await _dbContext.SaveChangesAsync();
    }
}