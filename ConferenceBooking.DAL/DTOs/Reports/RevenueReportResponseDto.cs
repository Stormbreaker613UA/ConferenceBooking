namespace ConferenceBooking.DAL.DTOs.Reports;

public class RevenueReportResponseDto
{
    public string ConferenceRoomName { get; set; } = string.Empty;

    public decimal Revenue { get; set; }
}