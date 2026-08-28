using ConferenceBooking.BLL.Models;
using ConferenceBooking.BLL.Services.Implementations;
using ConferenceBooking.DAL.Entities;
using FluentAssertions;
using Microsoft.Extensions.Options;

namespace ConferenceBooking.Tests.Services;

public class PriceCalculatorTests
{
    private PriceCalculator CreateCalculator()
    {
        var options = Options.Create(
            new PricingOptions
            {
                Rules =
                [
                    new()
                    {
                        StartTime = new TimeOnly(6,0),
                        EndTime = new TimeOnly(9,0),
                        Coefficient = 0.9m
                    },

                    new()
                    {
                        StartTime = new TimeOnly(12,0),
                        EndTime = new TimeOnly(14,0),
                        Coefficient = 1.15m
                    },

                    new()
                    {
                        StartTime = new TimeOnly(18,0),
                        EndTime = new TimeOnly(23,0),
                        Coefficient = 0.8m
                    }
                ]
            });

        return new PriceCalculator(options);
    }

    [Fact]
    public void CalculatePrice_ShouldThrow_WhenEndTimeLessThanStartTime()
    {
        var calculator = CreateCalculator();

        var room = new ConferenceRoom
        {
            HourlyRate = 1000
        };

        var act = () =>
            calculator.CalculatePrice(
                room,
                DateTime.Now,
                DateTime.Now.AddHours(-1),
                []);

        act.Should()
            .Throw<ArgumentException>();
    }

    [Fact]
    public void CalculatePrice_ShouldCalculateBasePrice()
    {
        var calculator = CreateCalculator();

        var room = new ConferenceRoom
        {
            HourlyRate = 1000
        };

        var result =
            calculator.CalculatePrice(
                room,
                new DateTime(2025, 1, 1, 9, 0, 0),
                new DateTime(2025, 1, 1, 11, 0, 0),
                []);

        result.Should().Be(2000);
    }

    [Fact]
    public void CalculatePrice_ShouldApplyMorningDiscount()
    {
        var calculator = CreateCalculator();

        var room = new ConferenceRoom
        {
            HourlyRate = 1000
        };

        var result =
            calculator.CalculatePrice(
                room,
                new DateTime(2025, 1, 1, 6, 0, 0),
                new DateTime(2025, 1, 1, 7, 0, 0),
                []);

        result.Should().Be(900);
    }

    [Fact]
    public void CalculatePrice_ShouldIncludeServicesPrice()
    {
        var calculator = CreateCalculator();

        var room = new ConferenceRoom
        {
            HourlyRate = 1000
        };

        var services = new List<Service>
        {
            new() { Price = 500 },
            new() { Price = 300 }
        };

        var result =
            calculator.CalculatePrice(
                room,
                new DateTime(2025, 1, 1, 9, 0, 0),
                new DateTime(2025, 1, 1, 10, 0, 0),
                services);

        result.Should().Be(1800);
    }
    [Fact]
    public void CalculatePrice_ShouldApplyPeakCoefficient()
    {
        var calculator = CreateCalculator();

        var room = new ConferenceRoom
        {
            HourlyRate = 1000
        };

        var result =
            calculator.CalculatePrice(
                room,
                new DateTime(2025, 1, 1, 12, 0, 0),
                new DateTime(2025, 1, 1, 13, 0, 0),
                []);

        result.Should().Be(1150);
    }
}