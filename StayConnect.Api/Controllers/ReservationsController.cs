using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using StayConnect.Api.Dtos;
using StayConnect.Api.Models;
using StayConnect.Api.Repositories;

namespace StayConnect.Api.Controllers;

[ApiController]
[Route("api/v1/reservations")]
public class ReservationsController : ControllerBase
{
    private readonly IReservationRepository _repo;
    private readonly IMapper _mapper;

    public ReservationsController(IReservationRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    // GET: api/v1/reservations?status=Confirmed
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReservationReadDto>>> GetReservations(
        [FromQuery] string? status)
    {
        var reservations = await _repo.GetAllAsync(status);
        return Ok(_mapper.Map<List<ReservationReadDto>>(reservations));
    }

    // GET: api/v1/reservations/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReservationReadDto>> GetReservationById(int id)
    {
        var reservation = await _repo.GetDetailsAsync(id);

        if (reservation == null)
            return NotFound(new { message = "Reservation not found." });

        return Ok(_mapper.Map<ReservationReadDto>(reservation));
    }

    // POST: api/v1/reservations
    // TotalPrice (nights x room price) and Status ("Confirmed") are set by the server
    [HttpPost]
    public async Task<ActionResult<ReservationReadDto>> CreateReservation(
        ReservationCreateDto dto)
    {
        if (dto.CheckOutDate <= dto.CheckInDate)
            return BadRequest(new { message = "Check-out must be after check-in." });

        if (dto.CheckInDate < DateOnly.FromDateTime(DateTime.Today))
            return BadRequest(new { message = "Check-in cannot be in the past." });

        var room = await _repo.GetRoomAsync(dto.RoomId);

        if (room == null)
            return BadRequest(new { message = "Room does not exist." });

        if (!room.IsActive)
            return BadRequest(new { message = "Room is not available for booking." });

        if (await _repo.HasOverlapAsync(
                dto.RoomId, dto.CheckInDate, dto.CheckOutDate, null))
            return Conflict(new
            {
                message = "Room is already booked for those dates."
            });

        var reservation = _mapper.Map<Reservation>(dto);
        reservation.Status = "Confirmed";
        reservation.CreatedAt = DateTime.UtcNow;
        reservation.TotalPrice = Total(
            dto.CheckInDate, dto.CheckOutDate, room.PricePerNight);

        await _repo.AddAsync(reservation);
        await _repo.SaveChangesAsync();

        var created = await _repo.GetDetailsAsync(reservation.Id);

        return CreatedAtAction(
            nameof(GetReservationById),
            new { id = reservation.Id },
            _mapper.Map<ReservationReadDto>(created));
    }

    // PUT: api/v1/reservations/1
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ReservationReadDto>> ReplaceReservation(
        int id, ReservationUpdateDto dto)
    {
        var reservation = await _repo.GetByIdAsync(id);

        if (reservation == null)
            return NotFound(new { message = "Reservation not found." });

        if (dto.CheckOutDate <= dto.CheckInDate)
            return BadRequest(new { message = "Check-out must be after check-in." });

        var room = await _repo.GetRoomAsync(dto.RoomId);

        if (room == null)
            return BadRequest(new { message = "Room does not exist." });

        if (dto.Status == "Confirmed" &&
            await _repo.HasOverlapAsync(
                dto.RoomId, dto.CheckInDate, dto.CheckOutDate, id))
            return Conflict(new
            {
                message = "Room is already booked for those dates."
            });

        _mapper.Map(dto, reservation);
        reservation.TotalPrice = Total(
            dto.CheckInDate, dto.CheckOutDate, room.PricePerNight);

        _repo.Update(reservation);
        await _repo.SaveChangesAsync();

        var updated = await _repo.GetDetailsAsync(id);
        return Ok(_mapper.Map<ReservationReadDto>(updated));
    }

    // PATCH: api/v1/reservations/1
    // e.g. {"status":"Cancelled"} or {"checkOutDate":"2027-03-10"}
    [HttpPatch("{id:int}")]
    public async Task<ActionResult<ReservationReadDto>> PatchReservation(
        int id, ReservationPatchDto dto)
    {
        var reservation = await _repo.GetByIdAsync(id);

        if (reservation == null)
            return NotFound(new { message = "Reservation not found." });

        var checkIn = dto.CheckInDate ?? reservation.CheckInDate;
        var checkOut = dto.CheckOutDate ?? reservation.CheckOutDate;
        var status = dto.Status ?? reservation.Status;

        if (checkOut <= checkIn)
            return BadRequest(new { message = "Check-out must be after check-in." });

        if (status == "Confirmed" &&
            await _repo.HasOverlapAsync(reservation.RoomId, checkIn, checkOut, id))
            return Conflict(new
            {
                message = "Room is already booked for those dates."
            });

        _mapper.Map(dto, reservation);

        // Recalculate the price only when the dates changed
        if (dto.CheckInDate.HasValue || dto.CheckOutDate.HasValue)
        {
            var room = await _repo.GetRoomAsync(reservation.RoomId);
            if (room != null)
                reservation.TotalPrice = Total(checkIn, checkOut, room.PricePerNight);
        }

        _repo.Update(reservation);
        await _repo.SaveChangesAsync();

        var updated = await _repo.GetDetailsAsync(id);
        return Ok(_mapper.Map<ReservationReadDto>(updated));
    }

    // DELETE: api/v1/reservations/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteReservation(int id)
    {
        var reservation = await _repo.GetByIdAsync(id);

        if (reservation == null)
            return NotFound(new { message = "Reservation not found." });

        _repo.Remove(reservation);
        await _repo.SaveChangesAsync();

        return NoContent();
    }

    private static decimal Total(DateOnly checkIn, DateOnly checkOut, decimal pricePerNight) =>
        (checkOut.DayNumber - checkIn.DayNumber) * pricePerNight;
}
