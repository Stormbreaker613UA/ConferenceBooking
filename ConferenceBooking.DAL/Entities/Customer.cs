namespace ConferenceBooking.DAL.Entities;

public class Customer : AuditableEntity
{
    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public ICollection<Booking> Bookings { get; set; }
    = new List<Booking>();
}
