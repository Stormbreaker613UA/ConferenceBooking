using ConferenceBooking.BLL.Models;
using ConferenceBooking.BLL.Services.Interfaces;
using ConferenceBooking.DAL.Entities;
using Microsoft.Extensions.Options;

namespace ConferenceBooking.BLL.Services.Implementations;

public class PriceCalculator : IPriceCalculator
{
    private readonly IReadOnlyCollection<PricingRule> _pricingRules;

    public PriceCalculator(
        IOptions<PricingOptions> options)
    {
        _pricingRules = options.Value.Rules;
    }

    public decimal CalculatePrice(
        ConferenceRoom conferenceRoom,
        DateTime startTime,
        DateTime endTime,
        IEnumerable<Service> selectedServices)
    {
        if (endTime <= startTime)
            throw new ArgumentException(
                "End time must be greater than start time.");

        decimal roomPrice = 0m;

        for (
            var current = startTime;
            current < endTime;
            current = current.AddHours(1))
        {
            roomPrice += conferenceRoom.HourlyRate *
                         GetCoefficient(
                             TimeOnly.FromDateTime(current));
        }

        decimal servicesPrice =
            selectedServices.Sum(x => x.Price);

        return roomPrice + servicesPrice;
    }

    private decimal GetCoefficient(
        TimeOnly currentTime)
    {
        var rule = _pricingRules.FirstOrDefault(x =>
            currentTime >= x.StartTime &&
            currentTime < x.EndTime);

        return rule?.Coefficient ?? 1m;
    }
}