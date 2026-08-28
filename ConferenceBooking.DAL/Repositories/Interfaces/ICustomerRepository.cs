using ConferenceBooking.DAL.Entities;

namespace ConferenceBooking.DAL.Repositories.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid id);

    Task<Customer?> GetByEmailAsync(string email);

    Task<List<Customer>> GetAllAsync();

    Task AddAsync(Customer customer);

    Task UpdateAsync(Customer customer);

    Task DeleteAsync(Customer customer);
}