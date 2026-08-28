using ConferenceBooking.DAL.DTOs.Customer;

namespace ConferenceBooking.BLL.Services.Interfaces;

public interface ICustomerService
{
    Task<CustomerResponseDto> CreateAsync(
        CreateCustomerRequestDto dto);

    Task<CustomerResponseDto?> GetByIdAsync(Guid id);

    Task<List<CustomerResponseDto>> GetAllAsync();

    Task DeleteAsync(Guid id);
}