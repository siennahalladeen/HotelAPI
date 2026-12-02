using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StayConnect.Api.Dtos;
using StayConnect.Api.Models;
using StayConnect.Api.Repositories;

namespace StayConnect.Api.Controllers;

[ApiController]
[Route("api/v1/hotels")]
public class HotelsController : ControllerBase
{
    private readonly IHotelRepository _repo;
    private readonly IMapper _mapper;

    public HotelsController(IHotelRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    // GET: api/v1/hotels
    // Retrieve all hotels, optionally filtered by city
    [HttpGet]
    public async Task<ActionResult<IEnumerable<HotelReadDto>>> GetHotels(
        [FromQuery] string? city)
    {
        var hotels = await _repo.GetAllAsync(city);
        return Ok(_mapper.Map<List<HotelReadDto>>(hotels));
    }

    // GET: api/v1/hotels/1
    // Retrieve a specific hotel by ID
    [HttpGet("{id:int}")]
    public async Task<ActionResult<HotelReadDto>> GetHotelById(int id)
    {
        var hotel = await _repo.GetDetailsAsync(id);

        if (hotel == null)
            return NotFound(new { message = "Hotel not found." });

        return Ok(_mapper.Map<HotelReadDto>(hotel));
    }

    // POST: api/v1/hotels
    // Create a new hotel
    [HttpPost]
    public async Task<ActionResult<HotelReadDto>> CreateHotel(HotelCreateDto dto)
    {
        var hotel = _mapper.Map<Hotel>(dto);

        await _repo.AddAsync(hotel);
        await _repo.SaveChangesAsync();

        var created = await _repo.GetDetailsAsync(hotel.Id);

        return CreatedAtAction(
            nameof(GetHotelById),
            new { id = hotel.Id },
            _mapper.Map<HotelReadDto>(created));
    }

    // PUT: api/v1/hotels/1
    // Replace the complete hotel
    [HttpPut("{id:int}")]
    public async Task<ActionResult<HotelReadDto>> ReplaceHotel(
        int id, HotelUpdateDto dto)
    {
        var hotel = await _repo.GetByIdAsync(id);

        if (hotel == null)
            return NotFound(new { message = "Hotel not found." });

        _mapper.Map(dto, hotel);
        _repo.Update(hotel);
        await _repo.SaveChangesAsync();

        var updated = await _repo.GetDetailsAsync(id);
        return Ok(_mapper.Map<HotelReadDto>(updated));
    }

    // PATCH: api/v1/hotels/1
    // Partially update a hotel (only the fields that are sent)
    [HttpPatch("{id:int}")]
    public async Task<ActionResult<HotelReadDto>> PatchHotel(
        int id, HotelPatchDto dto)
    {
        var hotel = await _repo.GetByIdAsync(id);

        if (hotel == null)
            return NotFound(new { message = "Hotel not found." });

        _mapper.Map(dto, hotel);
        _repo.Update(hotel);
        await _repo.SaveChangesAsync();

        var updated = await _repo.GetDetailsAsync(id);
        return Ok(_mapper.Map<HotelReadDto>(updated));
    }

    // DELETE: api/v1/hotels/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteHotel(int id)
    {
        var hotel = await _repo.GetByIdAsync(id);

        if (hotel == null)
            return NotFound(new { message = "Hotel not found." });

        try
        {
            _repo.Remove(hotel);
            await _repo.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            // Rooms use DeleteBehavior.Restrict, so a hotel with rooms cannot be deleted
            return Conflict(new
            {
                message = "Hotel cannot be deleted because it still has rooms."
            });
        }
    }
}
