namespace ConferenceBooking.DAL.Entities;

public class Booking : AuditableEntity
{
    public Guid ConferenceRoomId { get; set; }
    public ConferenceRoom ConferenceRoom { get; set; } = null!;

    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public decimal TotalPrice { get; set; }

    public ICollection<BookingSelectedService> SelectedServices { get; set; }
        = new List<BookingSelectedService>();
}