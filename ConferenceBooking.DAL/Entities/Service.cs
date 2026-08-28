namespace ConferenceBooking.DAL.Entities;

public class Service : AuditableEntity
{
    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public ICollection<ConferenceRoomAvailableService> ConferenceRoomServices { get; set; }
        = new List<ConferenceRoomAvailableService>();

    public ICollection<BookingSelectedService> BookingServices { get; set; }
        = new List<BookingSelectedService>();
}
