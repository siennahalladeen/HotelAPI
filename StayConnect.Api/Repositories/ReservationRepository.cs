using Microsoft.EntityFrameworkCore;
using StayConnect.Api.Data;
using StayConnect.Api.Models;

namespace StayConnect.Api.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly StayConnectDbContext _context;

    public ReservationRepository(StayConnectDbContext context)
    {
        _context = context;
    }

    public async Task<List<Reservation>> GetAllAsync(string? status)
    {
        IQueryable<Reservation> query = _context.Reservations
            .AsNoTracking()
            .Include(r => r.Room)
                .ThenInclude(room => room.Hotel);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.Status == status);

        return await query.OrderBy(r => r.Id).ToListAsync();
    }

    public Task<Reservation?> GetByIdAsync(int id) =>
        _context.Reservations.FirstOrDefaultAsync(r => r.Id == id);

    public Task<Reservation?> GetDetailsAsync(int id) =>
        _context.Reservations
            .AsNoTracking()
            .Include(r => r.Room)
                .ThenInclude(room => room.Hotel)
            .FirstOrDefaultAsync(r => r.Id == id);

    public Task<Room?> GetRoomAsync(int roomId) =>
        _context.Rooms.AsNoTracking().FirstOrDefaultAsync(r => r.Id == roomId);

    public Task<bool> HasOverlapAsync(
        int roomId, DateOnly checkIn, DateOnly checkOut, int? excludeReservationId) =>
        _context.Reservations.AnyAsync(res =>
            res.RoomId == roomId &&
            res.Status == "Confirmed" &&
            res.CheckInDate < checkOut &&
            res.CheckOutDate > checkIn &&
            (excludeReservationId == null || res.Id != excludeReservationId));

    public async Task AddAsync(Reservation reservation) =>
        await _context.Reservations.AddAsync(reservation);

    public void Update(Reservation reservation) =>
        _context.Reservations.Update(reservation);

    public void Remove(Reservation reservation) =>
        _context.Reservations.Remove(reservation);

    public Task SaveChangesAsync() => _context.SaveChangesAsync();
}
