using ConferenceBooking.DAL.DTOs.Reports;

namespace ConferenceBooking.BLL.Services.Interfaces;

public interface IReportService
{
    Task<List<RevenueReportResponseDto>>
        GetRevenueReportAsync();

    Task<List<PopularConferenceRoomResponseDto>>
        GetPopularConferenceRoomsAsync();

    Task<List<PopularServiceResponseDto>>
        GetPopularServicesAsync();
}