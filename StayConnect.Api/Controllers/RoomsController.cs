using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StayConnect.Api.Dtos;
using StayConnect.Api.Models;
using StayConnect.Api.Repositories;

namespace StayConnect.Api.Controllers;

[ApiController]
[Route("api/v1/rooms")]
public class RoomsController : ControllerBase
{
    private readonly IRoomRepository _repo;
    private readonly IMapper _mapper;

    public RoomsController(IRoomRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    // GET: api/v1/rooms
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomReadDto>>> GetRooms()
    {
        var rooms = await _repo.GetAllAsync();
        return Ok(_mapper.Map<List<RoomReadDto>>(rooms));
    }

    // GET: api/v1/rooms/availability
    [HttpGet("availability")]
    public async Task<ActionResult<IEnumerable<RoomAvailabilityDto>>> GetAvailableRooms(
        [FromQuery] DateOnly checkIn,
        [FromQuery] DateOnly checkOut,
        [FromQuery] int? hotelId,
        [FromQuery] int? guests)
    {
        if (checkIn == default || checkOut == default ||
            checkOut <= checkIn)
        {
            return BadRequest(new
            {
                message = "Check-out must be after check-in."
            });
        }

        if (checkIn < DateOnly.FromDateTime(DateTime.Today))
        {
            return BadRequest(new
            {
                message = "Check-in cannot be in the past."
            });
        }

        if (guests.HasValue && guests.Value < 1)
        {
            return BadRequest(new
            {
                message = "Guest count must be at least one."
            });
        }

        var rooms = await _repo.GetAvailableAsync(
            checkIn, checkOut, hotelId, guests);

        return Ok(_mapper.Map<List<RoomAvailabilityDto>>(rooms));
    }

    // GET: api/v1/rooms/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoomReadDto>> GetRoomById(int id)
    {
        var room = await _repo.GetDetailsAsync(id);

        if (room == null)
            return NotFound(new { message = "Room not found." });

        return Ok(_mapper.Map<RoomReadDto>(room));
    }

    // POST: api/v1/rooms
    [HttpPost]
    public async Task<ActionResult<RoomReadDto>> CreateRoom(RoomCreateDto dto)
    {
        var problem = await CheckReferencesAsync(
            dto.HotelId, dto.RoomTypeId, dto.RoomNumber, null);
        if (problem != null) return problem;

        var room = _mapper.Map<Room>(dto);

        await _repo.AddAsync(room);
        await _repo.SaveChangesAsync();

        var created = await _repo.GetDetailsAsync(room.Id);

        return CreatedAtAction(
            nameof(GetRoomById),
            new { id = room.Id },
            _mapper.Map<RoomReadDto>(created));
    }

    // PUT: api/v1/rooms/1
    [HttpPut("{id:int}")]
    public async Task<ActionResult<RoomReadDto>> ReplaceRoom(
        int id, RoomUpdateDto dto)
    {
        var room = await _repo.GetByIdAsync(id);

        if (room == null)
            return NotFound(new { message = "Room not found." });

        var problem = await CheckReferencesAsync(
            dto.HotelId, dto.RoomTypeId, dto.RoomNumber, id);
        if (problem != null) return problem;

        _mapper.Map(dto, room);
        _repo.Update(room);
        await _repo.SaveChangesAsync();

        var updated = await _repo.GetDetailsAsync(id);
        return Ok(_mapper.Map<RoomReadDto>(updated));
    }

    // PATCH: api/v1/rooms/1
    [HttpPatch("{id:int}")]
    public async Task<ActionResult<RoomReadDto>> PatchRoom(
        int id, RoomPatchDto dto)
    {
        var room = await _repo.GetByIdAsync(id);

        if (room == null)
            return NotFound(new { message = "Room not found." });

        var problem = await CheckReferencesAsync(
            room.HotelId,
            dto.RoomTypeId ?? room.RoomTypeId,
            dto.RoomNumber ?? room.RoomNumber,
            id);
        if (problem != null) return problem;

        _mapper.Map(dto, room);
        _repo.Update(room);
        await _repo.SaveChangesAsync();

        var updated = await _repo.GetDetailsAsync(id);
        return Ok(_mapper.Map<RoomReadDto>(updated));
    }

    // DELETE: api/v1/rooms/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteRoom(int id)
    {
        var room = await _repo.GetByIdAsync(id);

        if (room == null)
            return NotFound(new { message = "Room not found." });

        try
        {
            _repo.Remove(room);
            await _repo.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            // Reservations use DeleteBehavior.Restrict
            return Conflict(new
            {
                message = "Room cannot be deleted because it has reservations."
            });
        }
    }

    // Shared checks for POST / PUT / PATCH
    private async Task<ActionResult?> CheckReferencesAsync(
        int hotelId, int roomTypeId, string roomNumber, int? excludeRoomId)
    {
        if (!await _repo.HotelExistsAsync(hotelId))
            return BadRequest(new { message = "Hotel does not exist." });

        if (!await _repo.RoomTypeExistsAsync(roomTypeId))
            return BadRequest(new { message = "Room type does not exist." });

        if (await _repo.RoomNumberTakenAsync(hotelId, roomNumber, excludeRoomId))
            return Conflict(new
            {
                message = "That room number already exists in this hotel."
            });

        return null;
    }
}
