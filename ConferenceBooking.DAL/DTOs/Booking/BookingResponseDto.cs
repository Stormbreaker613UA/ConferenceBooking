namespace ConferenceBooking.DAL.DTOs.Booking;

public class BookingResponseDto
{
    public Guid Id { get; set; }

    public Guid ConferenceRoomId { get; set; }

    public string ConferenceRoomName { get; set; } = string.Empty;

    public Guid CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public decimal TotalPrice { get; set; }

    public List<string> Services { get; set; } = [];
}
