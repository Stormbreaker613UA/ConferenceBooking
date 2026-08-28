namespace ConferenceBooking.DAL.DTOs.Customer;

public class CustomerResponseDto
{
    public Guid Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}