using StayConnect.Api.Models;

namespace StayConnect.Api.Repositories;

public interface IHotelRepository
{
    Task<List<Hotel>> GetAllAsync(string? city);
    Task<Hotel?> GetByIdAsync(int id);       // tracked, for update/delete
    Task<Hotel?> GetDetailsAsync(int id);    // read-only, includes Rooms
    Task AddAsync(Hotel hotel);
    void Update(Hotel hotel);
    void Remove(Hotel hotel);
    Task SaveChangesAsync();
}
