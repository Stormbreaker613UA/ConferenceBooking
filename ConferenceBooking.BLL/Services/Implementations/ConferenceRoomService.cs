using ConferenceBooking.BLL.Services.Interfaces;
using ConferenceBooking.DAL.DTOs.Booking;
using ConferenceBooking.DAL.DTOs.ConferenceRoom;
using ConferenceBooking.DAL.Entities;
using ConferenceBooking.DAL.Repositories.Interfaces;

namespace ConferenceBooking.BLL.Services.Implementations;

public class ConferenceRoomService : IConferenceRoomService
{
    private readonly IConferenceRoomRepository _conferenceRoomRepository;

    public ConferenceRoomService(
        IConferenceRoomRepository conferenceRoomRepository)
    {
        _conferenceRoomRepository = conferenceRoomRepository;
    }

    public async Task<ConferenceRoomResponseDto> CreateAsync(
        CreateConferenceRoomRequestDto dto)
    {
        var room = new ConferenceRoom
        {
            Name = dto.Name,
            Capacity = dto.Capacity,
            HourlyRate = dto.HourlyRate
        };

        await _conferenceRoomRepository.AddAsync(room);

        return new ConferenceRoomResponseDto
        {
            Id = room.Id,
            Name = room.Name,
            Capacity = room.Capacity,
            HourlyRate = room.HourlyRate
        };
    }

    public async Task UpdateAsync(
        Guid id,
        UpdateConferenceRoomRequestDto dto)
    {
        var room = await _conferenceRoomRepository.GetByIdAsync(id);

        if (room is null)
            throw new KeyNotFoundException("Conference room not found.");

        room.Name = dto.Name;
        room.Capacity = dto.Capacity;
        room.HourlyRate = dto.HourlyRate;

        await _conferenceRoomRepository.UpdateAsync(room);
    }

    public async Task DeleteAsync(Guid id)
    {
        var room = await _conferenceRoomRepository.GetByIdAsync(id);

        if (room is null)
            throw new KeyNotFoundException("Conference room not found.");

        await _conferenceRoomRepository.DeleteAsync(room);
    }

    public async Task<ConferenceRoomResponseDto?> GetByIdAsync(Guid id)
    {
        var room = await _conferenceRoomRepository.GetByIdAsync(id);

        if (room is null)
            return null;

        return new ConferenceRoomResponseDto
        {
            Id = room.Id,
            Name = room.Name,
            Capacity = room.Capacity,
            HourlyRate = room.HourlyRate
        };
    }

    public async Task<List<ConferenceRoomResponseDto>> GetAllAsync()
    {
        var rooms = await _conferenceRoomRepository.GetAllAsync();

        return rooms
            .Select(x => new ConferenceRoomResponseDto
            {
                Id = x.Id,
                Name = x.Name,
                Capacity = x.Capacity,
                HourlyRate = x.HourlyRate
            })
            .ToList();
    }

    public async Task<List<ConferenceRoomResponseDto>> GetAvailableAsync(
        SearchAvailableConferenceRoomsRequestDto dto)
    {
        var rooms = await _conferenceRoomRepository.GetAvailableAsync(
            dto.StartTime,
            dto.EndTime,
            dto.Capacity);

        return rooms
            .Select(x => new ConferenceRoomResponseDto
            {
                Id = x.Id,
                Name = x.Name,
                Capacity = x.Capacity,
                HourlyRate = x.HourlyRate
            })
            .ToList();
    }
}
