namespace ConferenceBooking.DAL.DTOs.Booking;

public class CreateBookingRequestDto
{
    public Guid ConferenceRoomId { get; set; }

    public Guid CustomerId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public List<Guid> ServiceIds { get; set; } = [];
}
