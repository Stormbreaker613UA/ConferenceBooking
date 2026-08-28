namespace ConferenceBooking.DAL.DTOs.ConferenceRoom;

public class ConferenceRoomResponseDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public decimal HourlyRate { get; set; }

    public List<string> AvailableServices { get; set; } = [];
}