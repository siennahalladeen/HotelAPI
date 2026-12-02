using Microsoft.EntityFrameworkCore;
using StayConnect.Api.Data;
using StayConnect.Api.Models;

namespace StayConnect.Api.Repositories;

public class HotelRepository : IHotelRepository
{
    private readonly StayConnectDbContext _context;

    public HotelRepository(StayConnectDbContext context)
    {
        _context = context;
    }

    public async Task<List<Hotel>> GetAllAsync(string? city)
    {
        IQueryable<Hotel> query = _context.Hotels
            .AsNoTracking()
            .Include(h => h.Rooms);

        if (!string.IsNullOrWhiteSpace(city))
            query = query.Where(h => h.City == city);

        return await query.OrderBy(h => h.Id).ToListAsync();
    }

    public Task<Hotel?> GetByIdAsync(int id) =>
        _context.Hotels.FirstOrDefaultAsync(h => h.Id == id);

    public Task<Hotel?> GetDetailsAsync(int id) =>
        _context.Hotels
            .AsNoTracking()
            .Include(h => h.Rooms)
            .FirstOrDefaultAsync(h => h.Id == id);

    public async Task AddAsync(Hotel hotel) =>
        await _context.Hotels.AddAsync(hotel);

    public void Update(Hotel hotel) => _context.Hotels.Update(hotel);

    public void Remove(Hotel hotel) => _context.Hotels.Remove(hotel);

    public Task SaveChangesAsync() => _context.SaveChangesAsync();
}
