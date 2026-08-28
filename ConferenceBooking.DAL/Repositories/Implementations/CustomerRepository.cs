using ConferenceBooking.DAL.DbContexts;
using ConferenceBooking.DAL.Entities;
using ConferenceBooking.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConferenceBooking.DAL.Repositories.Implementations;

public class CustomerRepository : ICustomerRepository
{
    private readonly ConferenceBookingDbContext _dbContext;

    public CustomerRepository(ConferenceBookingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Customer?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Customers
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Customer?> GetByEmailAsync(string email)
    {
        return await _dbContext.Customers
            .FirstOrDefaultAsync(x => x.Email == email);
    }

    public async Task<List<Customer>> GetAllAsync()
    {
        return await _dbContext.Customers.ToListAsync();
    }

    public async Task AddAsync(Customer customer)
    {
        await _dbContext.Customers.AddAsync(customer);

        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Customer customer)
    {
        _dbContext.Customers.Update(customer);

        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(Customer customer)
    {
        _dbContext.Customers.Remove(customer);

        await _dbContext.SaveChangesAsync();
    }
}