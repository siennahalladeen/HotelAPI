
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StayConnect.Api.Data;

namespace StayConnect.Api.Controllers;

[ApiController]
[Route("api/v1/rooms")]
public class RoomsController : ControllerBase
{
    private readonly StayConnectDbContext _context;

    public RoomsController(StayConnectDbContext context)
    {
        _context = context;
    }

    // GET: api/v1/rooms
    [HttpGet]
    public async Task<IActionResult> GetRooms()
    {
        var rooms = await _context.Rooms
            .AsNoTracking()
            .Select(r => new
            {
                r.Id,
                r.RoomNumber,
                r.HotelId,
                HotelName = r.Hotel.Name,
                RoomType = r.RoomType.Name,
                r.PricePerNight,
                r.IsActive
            })
            .ToListAsync();

        return Ok(rooms);
    }

    // GET: api/v1/rooms/availability
    [HttpGet("availability")]
    public async Task<IActionResult> GetAvailableRooms(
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

        var query = _context.Rooms
            .AsNoTracking()
            .Where(r => r.IsActive);

        if (hotelId.HasValue)
            query = query.Where(r => r.HotelId == hotelId.Value);

        if (guests.HasValue)
            query = query.Where(r =>
                r.RoomType.MaxGuests >= guests.Value);

        // Exclude rooms with overlapping confirmed reservations
        query = query.Where(r =>
            !r.Reservations.Any(res =>
                res.Status == "Confirmed" &&
                res.CheckInDate < checkOut &&
                res.CheckOutDate > checkIn));

        var rooms = await query
            .Select(r => new
            {
                r.Id,
                r.RoomNumber,
                r.HotelId,
                HotelName = r.Hotel.Name,
                RoomType = r.RoomType.Name,
                MaxGuests = r.RoomType.MaxGuests,
                r.PricePerNight
            })
            .ToListAsync();

        return Ok(rooms);
    }
}
