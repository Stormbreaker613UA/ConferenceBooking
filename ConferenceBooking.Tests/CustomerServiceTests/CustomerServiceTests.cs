using ConferenceBooking.BLL.Services.Implementations;
using ConferenceBooking.DAL.DTOs.Customer;
using ConferenceBooking.DAL.Entities;
using ConferenceBooking.DAL.Repositories.Interfaces;
using FluentAssertions;
using Moq;

namespace ConferenceBooking.Tests.Services;

public class CustomerServiceTests
{
    private readonly Mock<ICustomerRepository> _customerRepository =
        new();

    private CustomerService CreateService()
    {
        return new CustomerService(
            _customerRepository.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateCustomer()
    {
        var service = CreateService();

        var dto = new CreateCustomerRequestDto
        {
            FullName = "Test User",
            Email = "test@test.com"
        };

        _customerRepository
            .Setup(x => x.GetByEmailAsync(dto.Email))
            .ReturnsAsync((Customer?)null);

        var result =
            await service.CreateAsync(dto);

        result.Should().NotBeNull();
        result.FullName.Should().Be(dto.FullName);
        result.Email.Should().Be(dto.Email);

        _customerRepository.Verify(
            x => x.AddAsync(It.IsAny<Customer>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenEmailAlreadyExists()
    {
        var service = CreateService();

        _customerRepository
            .Setup(x => x.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(new Customer());

        var act = () => service.CreateAsync(
            new CreateCustomerRequestDto
            {
                FullName = "Test",
                Email = "test@test.com"
            });

        await act.Should()
            .ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnCustomer()
    {
        var service = CreateService();

        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            FullName = "Test User",
            Email = "test@test.com"
        };

        _customerRepository
            .Setup(x => x.GetByIdAsync(customer.Id))
            .ReturnsAsync(customer);

        var result =
            await service.GetByIdAsync(customer.Id);

        result.Should().NotBeNull();
        result!.Id.Should().Be(customer.Id);
    }

    [Fact]
    public async Task DeleteAsync_ShouldThrow_WhenCustomerNotFound()
    {
        var service = CreateService();

        _customerRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Customer?)null);

        var act = () =>
            service.DeleteAsync(Guid.NewGuid());

        await act.Should()
            .ThrowAsync<KeyNotFoundException>();
    }
}

