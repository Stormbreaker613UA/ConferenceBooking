namespace ConferenceBooking.DAL.DTOs.Reports;

public class PopularServiceResponseDto
{
    public string ServiceName { get; set; } = string.Empty;

    public int BookingCount { get; set; }
}
