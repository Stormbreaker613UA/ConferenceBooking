namespace ConferenceBooking.DAL.DTOs.Booking;

public class SearchAvailableConferenceRoomsRequestDto
{
    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public int Capacity { get; set; }
}