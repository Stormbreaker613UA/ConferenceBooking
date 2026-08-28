using ConferenceBooking.BLL.Services.Interfaces;
using ConferenceBooking.DAL.DTOs.Booking;
using ConferenceBooking.DAL.Entities;
using ConferenceBooking.DAL.Repositories.Interfaces;

namespace ConferenceBooking.BLL.Services.Implementations;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IConferenceRoomRepository _conferenceRoomRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly IPriceCalculator _priceCalculator;

    public BookingService(
        IBookingRepository bookingRepository,
        IConferenceRoomRepository conferenceRoomRepository,
        ICustomerRepository customerRepository,
        IServiceRepository serviceRepository,
        IPriceCalculator priceCalculator)
    {
        _bookingRepository = bookingRepository;
        _conferenceRoomRepository = conferenceRoomRepository;
        _customerRepository = customerRepository;
        _serviceRepository = serviceRepository;
        _priceCalculator = priceCalculator;
    }

    public async Task<BookingResponseDto> CreateAsync(
        CreateBookingRequestDto dto)
    {
        if (dto.EndTime <= dto.StartTime)
        {
            throw new ArgumentException(
                "EndTime must be greater than StartTime.");
        }

        var conferenceRoom =
            await _conferenceRoomRepository.GetByIdAsync(
                dto.ConferenceRoomId);

        if (conferenceRoom is null)
        {
            throw new KeyNotFoundException(
                "Conference room not found.");
        }

        var customer =
            await _customerRepository.GetByIdAsync(
                dto.CustomerId);

        if (customer is null)
        {
            throw new KeyNotFoundException(
                "Customer not found.");
        }

        bool hasOverlap =
            await _bookingRepository.HasOverlappingBookingAsync(
                dto.ConferenceRoomId,
                dto.StartTime,
                dto.EndTime);

        if (hasOverlap)
        {
            throw new InvalidOperationException(
                "Conference room is already booked for this period.");
        }

        var selectedServices = new List<Service>();

        foreach (var serviceId in dto.ServiceIds)
        {
            var service =
                await _serviceRepository.GetByIdAsync(serviceId);

            if (service is null)
            {
                throw new KeyNotFoundException(
                    $"Service '{serviceId}' not found.");
            }

            selectedServices.Add(service);
        }

        decimal totalPrice = 
            _priceCalculator.CalculatePrice(
                conferenceRoom,
                dto.StartTime,
                dto.EndTime,
                selectedServices);

        var booking = new Booking
        {
            ConferenceRoomId = dto.ConferenceRoomId,
            CustomerId = dto.CustomerId,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            TotalPrice = totalPrice
        };

        foreach (var service in selectedServices)
        {
            booking.SelectedServices.Add(
                new BookingSelectedService
                {
                    ServiceId = service.Id
                });
        }

        await _bookingRepository.AddAsync(booking);

        return await GetByIdAsync(booking.Id)
            ?? throw new InvalidOperationException(
                "Booking created but could not be loaded.");
    }

    public async Task<List<BookingResponseDto>> GetAllAsync()
    {
        var bookings = await _bookingRepository.GetAllAsync();

        return bookings
            .Select(x => new BookingResponseDto
            {
                Id = x.Id,
                ConferenceRoomId = x.ConferenceRoomId,
                CustomerId = x.CustomerId,
                ConferenceRoomName = x.ConferenceRoom?.Name ?? string.Empty,
                CustomerName = x.Customer?.FullName ?? string.Empty,
                StartTime = x.StartTime,
                EndTime = x.EndTime,
                TotalPrice = x.TotalPrice,
                Services = x.SelectedServices
                    .Select(s => s.Service.Name)
                    .ToList()
            })
            .ToList();
    }

    public async Task<BookingResponseDto?> GetByIdAsync(Guid id)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);

        if (booking is null)
        {
            return null;
        }

        return new BookingResponseDto
        {
            Id = booking.Id,
            ConferenceRoomId = booking.ConferenceRoomId,
            CustomerId = booking.CustomerId,
            ConferenceRoomName = booking.ConferenceRoom.Name,
            CustomerName = booking.Customer.FullName,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            TotalPrice = booking.TotalPrice,
            Services = booking.SelectedServices
                .Select(x => x.Service.Name)
                .ToList()
        };
    }

    public async Task DeleteAsync(Guid id)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);

        if (booking is null)
        {
            throw new KeyNotFoundException(
                "Booking not found.");
        }

        await _bookingRepository.DeleteAsync(booking);
    }
}