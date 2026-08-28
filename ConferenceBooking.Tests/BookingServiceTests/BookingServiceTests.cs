using ConferenceBooking.BLL.Services.Implementations;
using ConferenceBooking.BLL.Services.Interfaces;
using ConferenceBooking.DAL.DTOs.Booking;
using ConferenceBooking.DAL.Entities;
using ConferenceBooking.DAL.Repositories.Interfaces;
using FluentAssertions;
using Moq;

namespace ConferenceBooking.Tests.Services;

public class BookingServiceTests
{
    private readonly Mock<IBookingRepository> _bookingRepository = new();

    private readonly Mock<IConferenceRoomRepository>
        _conferenceRoomRepository = new();

    private readonly Mock<ICustomerRepository>
        _customerRepository = new();

    private readonly Mock<IServiceRepository>
        _serviceRepository = new();

    private readonly Mock<IPriceCalculator>
        _priceCalculator = new();

    private BookingService CreateService()
    {
        return new BookingService(
            _bookingRepository.Object,
            _conferenceRoomRepository.Object,
            _customerRepository.Object,
            _serviceRepository.Object,
            _priceCalculator.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenRoomNotFound()
    {
        // Arrange

        var service = CreateService();

        _conferenceRoomRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((ConferenceRoom?)null);

        var dto = new CreateBookingRequestDto
        {
            ConferenceRoomId = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            StartTime = DateTime.Now,
            EndTime = DateTime.Now.AddHours(1)
        };

        // Act

        Func<Task> act = () => service.CreateAsync(dto);

        // Assert

        await act.Should()
            .ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenCustomerNotFound()
    {
        // Arrange

        var service = CreateService();

        _conferenceRoomRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(new ConferenceRoom());

        _customerRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Customer?)null);

        var dto = new CreateBookingRequestDto
        {
            ConferenceRoomId = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            StartTime = DateTime.Now,
            EndTime = DateTime.Now.AddHours(1)
        };

        // Act

        Func<Task> act = () => service.CreateAsync(dto);

        // Assert

        await act.Should()
            .ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenBookingOverlaps()
    {
        // Arrange

        var service = CreateService();

        _conferenceRoomRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(new ConferenceRoom());

        _customerRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(new Customer());

        _bookingRepository
            .Setup(x => x.HasOverlappingBookingAsync(
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>()))
            .ReturnsAsync(true);

        var dto = new CreateBookingRequestDto
        {
            ConferenceRoomId = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            StartTime = DateTime.Now,
            EndTime = DateTime.Now.AddHours(1)
        };

        // Act

        Func<Task> act = () => service.CreateAsync(dto);

        // Assert

        await act.Should()
            .ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateBookingSuccessfully()
    {
        // Arrange

        var service = CreateService();

        var room = new ConferenceRoom
        {
            Id = Guid.NewGuid(),
            Name = "Room A",
            HourlyRate = 2000
        };

        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            FullName = "Test User",
            Email = "test@test.com"
        };

        _conferenceRoomRepository
            .Setup(x => x.GetByIdAsync(room.Id))
            .ReturnsAsync(room);

        _customerRepository
            .Setup(x => x.GetByIdAsync(customer.Id))
            .ReturnsAsync(customer);

        _bookingRepository
            .Setup(x => x.HasOverlappingBookingAsync(
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>()))
            .ReturnsAsync(false);

        _priceCalculator
            .Setup(x => x.CalculatePrice(
                It.IsAny<ConferenceRoom>(),
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>(),
                It.IsAny<IEnumerable<Service>>()))
            .Returns(4000);

        _bookingRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(new Booking
            {
                Id = Guid.NewGuid(),
                ConferenceRoom = room,
                Customer = customer,
                SelectedServices = []
            });

        var dto = new CreateBookingRequestDto
        {
            ConferenceRoomId = room.Id,
            CustomerId = customer.Id,
            StartTime = DateTime.Now,
            EndTime = DateTime.Now.AddHours(2),
            ServiceIds = []
        };

        // Act

        await service.CreateAsync(dto);

        // Assert

        _bookingRepository.Verify(
            x => x.AddAsync(It.IsAny<Booking>()),
            Times.Once);
    }
}