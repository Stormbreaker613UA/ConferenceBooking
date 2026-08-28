using System.ComponentModel.DataAnnotations;
namespace ConferenceBooking.BLL.Models;

public class PricingRule
{
    [Required]
    public TimeOnly StartTime { get; init; }

    [Required]
    public TimeOnly EndTime { get; init; }
    
    [Range(0.1, 10)]
    public decimal Coefficient { get; init; }
}