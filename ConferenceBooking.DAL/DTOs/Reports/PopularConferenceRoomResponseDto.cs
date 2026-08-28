namespace ConferenceBooking.DAL.DTOs.Reports;

public class PopularConferenceRoomResponseDto
{
    public string ConferenceRoomName { get; set; } = string.Empty;

    public int BookingCount { get; set; }
}