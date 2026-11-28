
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StayConnect.Api.Data;

namespace StayConnect.Api.Controllers;

[ApiController]
[Route("api/v1/hotels")]
public class HotelsController : ControllerBase
{
    private readonly StayConnectDbContext _context;

    public HotelsController(StayConnectDbContext context)
    {
        _context = context;
    }

    // GET: api/v1/hotels
    // Retrieve all hotels, optionally filtered by city
    [HttpGet]
    public async Task<IActionResult> GetHotels(
        [FromQuery] string? city)
    {
        var query = _context.Hotels.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(city))
        {
            query = query.Where(h => h.City == city);
        }

        var hotels = await query
            .Select(h => new
            {
                h.Id,
                h.Name,
                h.City,
                h.Country,
                h.Address,
                h.Description,
                RoomCount = h.Rooms.Count
            })
            .ToListAsync();

        return Ok(hotels);
    }

    // GET: api/v1/hotels/1
    // Retrieve a specific hotel by ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetHotelById(int id)
    {
        var hotel = await _context.Hotels
            .AsNoTracking()
            .Where(h => h.Id == id)
            .Select(h => new
            {
                h.Id,
                h.Name,
                h.City,
                h.Country,
                h.Address,
                h.Description,
                RoomCount = h.Rooms.Count
            })
            .FirstOrDefaultAsync();

        if (hotel == null)
        {
            return NotFound(new
            {
                message = "Hotel not found."
            });
        }

        return Ok(hotel);
    }
}
