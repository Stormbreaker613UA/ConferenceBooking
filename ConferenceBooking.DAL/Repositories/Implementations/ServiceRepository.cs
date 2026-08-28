using ConferenceBooking.DAL.DbContexts;
using ConferenceBooking.DAL.Entities;
using ConferenceBooking.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConferenceBooking.DAL.Repositories.Implementations;

public class ServiceRepository : IServiceRepository
{
    private readonly ConferenceBookingDbContext _dbContext;

    public ServiceRepository(
        ConferenceBookingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Service?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Services
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Service>> GetAllAsync()
    {
        return await _dbContext.Services
            .ToListAsync();
    }

    public async Task AddAsync(Service service)
    {
        await _dbContext.Services.AddAsync(service);

        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Service service)
    {
        _dbContext.Services.Update(service);

        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(Service service)
    {
        _dbContext.Services.Remove(service);

        await _dbContext.SaveChangesAsync();
    }
}