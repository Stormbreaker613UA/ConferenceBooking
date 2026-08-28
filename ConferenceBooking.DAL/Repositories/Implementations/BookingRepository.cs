using ConferenceBooking.DAL.DbContexts;
using ConferenceBooking.DAL.Entities;
using ConferenceBooking.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConferenceBooking.DAL.Repositories.Implementations;

public class BookingRepository : IBookingRepository
{
    private readonly ConferenceBookingDbContext _dbContext;

    public BookingRepository(ConferenceBookingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Booking?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Bookings
            .Include(x => x.ConferenceRoom)
            .Include(x => x.Customer)
            .Include(x => x.SelectedServices)
                .ThenInclude(x => x.Service)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Booking>> GetAllAsync()
    {
        return await _dbContext.Bookings
            .Include(x => x.ConferenceRoom)
            .Include(x => x.Customer)
            .Include(x=> x.SelectedServices)
            .ThenInclude(x => x.Service)
            .ToListAsync();
    }

    public async Task AddAsync(Booking booking)
    {
        await _dbContext.Bookings.AddAsync(booking);

        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Booking booking)
    {
        _dbContext.Bookings.Update(booking);

        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(Booking booking)
    {
        _dbContext.Bookings.Remove(booking);

        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> HasOverlappingBookingAsync(
        Guid conferenceRoomId,
        DateTime startTime,
        DateTime endTime)
    {
        return await _dbContext.Bookings.AnyAsync(x =>
            x.ConferenceRoomId == conferenceRoomId &&
            startTime < x.EndTime &&
            endTime > x.StartTime);
    }
}