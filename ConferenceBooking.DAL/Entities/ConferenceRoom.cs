namespace ConferenceBooking.DAL.Entities;

public class ConferenceRoom : AuditableEntity
{
    public string Name { get; set; } = null!;

    public int Capacity { get; set; }

    public decimal HourlyRate { get; set; }

    public ICollection<ConferenceRoomAvailableService> ConferenceRoomServices { get; set; }
        = new List<ConferenceRoomAvailableService>();

    public ICollection<Booking> Bookings { get; set; }
        = new List<Booking>();
}
