namespace ConferenceBooking.DAL.Entities;

public class ConferenceRoomAvailableService
{
    public Guid ConferenceRoomId { get; set; }

    public ConferenceRoom ConferenceRoom { get; set; } = null!;

    public Guid ServiceId { get; set; }

    public Service Service { get; set; } = null!;
}
