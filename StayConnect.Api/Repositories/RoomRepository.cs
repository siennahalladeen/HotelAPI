using Microsoft.EntityFrameworkCore;
using StayConnect.Api.Data;
using StayConnect.Api.Models;

namespace StayConnect.Api.Repositories;

public class RoomRepository : IRoomRepository
{
    private readonly StayConnectDbContext _context;

    public RoomRepository(StayConnectDbContext context)
    {
        _context = context;
    }

    public Task<List<Room>> GetAllAsync() =>
        _context.Rooms
            .AsNoTracking()
            .Include(r => r.Hotel)
            .Include(r => r.RoomType)
            .OrderBy(r => r.Id)
            .ToListAsync();

    // Same logic your original availability endpoint used
    public Task<List<Room>> GetAvailableAsync(
        DateOnly checkIn, DateOnly checkOut, int? hotelId, int? guests)
    {
        var query = _context.Rooms
            .AsNoTracking()
            .Include(r => r.Hotel)
            .Include(r => r.RoomType)
            .Where(r => r.IsActive);

        if (hotelId.HasValue)
            query = query.Where(r => r.HotelId == hotelId.Value);

        if (guests.HasValue)
            query = query.Where(r => r.RoomType.MaxGuests >= guests.Value);

        // Exclude rooms with overlapping confirmed reservations
        query = query.Where(r =>
            !r.Reservations.Any(res =>
                res.Status == "Confirmed" &&
                res.CheckInDate < checkOut &&
                res.CheckOutDate > checkIn));

        return query.ToListAsync();
    }

    public Task<Room?> GetByIdAsync(int id) =>
        _context.Rooms.FirstOrDefaultAsync(r => r.Id == id);

    public Task<Room?> GetDetailsAsync(int id) =>
        _context.Rooms
            .AsNoTracking()
            .Include(r => r.Hotel)
            .Include(r => r.RoomType)
            .FirstOrDefaultAsync(r => r.Id == id);

    public Task<bool> HotelExistsAsync(int hotelId) =>
        _context.Hotels.AnyAsync(h => h.Id == hotelId);

    public Task<bool> RoomTypeExistsAsync(int roomTypeId) =>
        _context.RoomTypes.AnyAsync(t => t.Id == roomTypeId);

    public Task<bool> RoomNumberTakenAsync(
        int hotelId, string roomNumber, int? excludeRoomId) =>
        _context.Rooms.AnyAsync(r =>
            r.HotelId == hotelId &&
            r.RoomNumber == roomNumber &&
            (excludeRoomId == null || r.Id != excludeRoomId));

    public async Task AddAsync(Room room) =>
        await _context.Rooms.AddAsync(room);

    public void Update(Room room) => _context.Rooms.Update(room);

    public void Remove(Room room) => _context.Rooms.Remove(room);

    public Task SaveChangesAsync() => _context.SaveChangesAsync();
}
