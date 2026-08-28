namespace ConferenceBooking.DAL.DTOs.ConferenceRoom;

public class UpdateConferenceRoomRequestDto
{
    public string Name { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public decimal HourlyRate { get; set; }

    public List<Guid> ServiceIds { get; set; } = [];
}
