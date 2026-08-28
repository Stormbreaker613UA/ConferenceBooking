using ConferenceBooking.BLL.Services.Interfaces;
using ConferenceBooking.DAL.DTOs.Customer;
using ConferenceBooking.DAL.Entities;
using ConferenceBooking.DAL.Repositories.Interfaces;

namespace ConferenceBooking.BLL.Services.Implementations;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<CustomerResponseDto> CreateAsync(CreateCustomerRequestDto dto)
    {
        var existingCustomer =
            await _customerRepository.GetByEmailAsync(
                dto.Email);

        if (existingCustomer is not null)
            throw new InvalidOperationException("Customer with this email already exists.");

        var customer = new Customer
        {
            FullName = dto.FullName,
            Email = dto.Email
        };

        await _customerRepository.AddAsync(customer);

        return new CustomerResponseDto
        {
            Id = customer.Id,
            FullName = customer.FullName,
            Email = customer.Email
        };
    }

    public async Task<CustomerResponseDto?> GetByIdAsync(Guid id)
    {
        var customer = await _customerRepository.GetByIdAsync(id);

        if (customer is null)
            return null;

        return new CustomerResponseDto
        {
            Id = customer.Id,
            FullName = customer.FullName,
            Email = customer.Email
        };
    }

    public async Task<List<CustomerResponseDto>> GetAllAsync()
    {
        var customers =
            await _customerRepository.GetAllAsync();

        return customers
            .Select(x => new CustomerResponseDto
            {
                Id = x.Id,
                FullName = x.FullName,
                Email = x.Email
            })
            .ToList();
    }

    public async Task DeleteAsync(Guid id)
    {
        var customer =
            await _customerRepository.GetByIdAsync(id);

        if (customer is null)
            throw new KeyNotFoundException(
                "Customer not found.");

        await _customerRepository.DeleteAsync(customer);
    }
}