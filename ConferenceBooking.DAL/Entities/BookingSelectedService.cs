namespace ConferenceBooking.DAL.Entities;

public class BookingSelectedService
{
    public Guid BookingId { get; set; }

    public Booking Booking { get; set; } = null!;

    public Guid ServiceId { get; set; }

    public Service Service { get; set; } = null!;
}