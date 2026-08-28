using ConferenceBooking.DAL.Entities;

namespace ConferenceBooking.BLL.Services.Interfaces;

public interface IPriceCalculator
{
    decimal CalculatePrice(
        ConferenceRoom conferenceRoom,
        DateTime startTime,
        DateTime endTime,
        IEnumerable<Service> selectedServices);
}