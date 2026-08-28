using System.ComponentModel.DataAnnotations;
namespace ConferenceBooking.BLL.Models;


public class PricingOptions
{
    [Required]
    public List<PricingRule> Rules { get; set; } = [];
}
