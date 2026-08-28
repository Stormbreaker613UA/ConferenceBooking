using ConferenceBooking.BLL.Services.Interfaces;
using ConferenceBooking.DAL.DTOs.Reports;
using ConferenceBooking.DAL.Repositories.Interfaces;

namespace ConferenceBooking.BLL.Services.Implementations;

public class ReportService : IReportService
{
    private readonly IBookingRepository _bookingRepository;

    public ReportService(
        IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    public async Task<List<RevenueReportResponseDto>>
        GetRevenueReportAsync()
    {
        var bookings = await _bookingRepository.GetAllAsync();

        return bookings
            .GroupBy(x => x.ConferenceRoom.Name)
            .Select(x => new RevenueReportResponseDto
            {
                ConferenceRoomName = x.Key,
                Revenue = x.Sum(b => b.TotalPrice)
            })
            .ToList();
    }

    public async Task<List<PopularConferenceRoomResponseDto>>
        GetPopularConferenceRoomsAsync()
    {
        var bookings = await _bookingRepository.GetAllAsync();

        return bookings
            .GroupBy(x => x.ConferenceRoom.Name)
            .Select(x => new PopularConferenceRoomResponseDto
            {
                ConferenceRoomName = x.Key,
                BookingCount = x.Count()
            })
            .OrderByDescending(x => x.BookingCount)
            .ToList();
    }

    public async Task<List<PopularServiceResponseDto>>
        GetPopularServicesAsync()
    {
        var bookings = await _bookingRepository.GetAllAsync();

        return bookings
            .SelectMany(x => x.SelectedServices)
            .GroupBy(x => x.Service.Name)
            .Select(x => new PopularServiceResponseDto
            {
                ServiceName = x.Key,
                BookingCount = x.Count()
            })
            .OrderByDescending(x => x.BookingCount)
            .ToList();
    }
}