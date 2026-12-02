using StayConnect.Api.Models;

namespace StayConnect.Api.Repositories;

public interface IRoomRepository
{
    Task<List<Room>> GetAllAsync();
    Task<List<Room>> GetAvailableAsync(
        DateOnly checkIn, DateOnly checkOut, int? hotelId, int? guests);
    Task<Room?> GetByIdAsync(int id);       // tracked, for update/delete
    Task<Room?> GetDetailsAsync(int id);    // read-only, includes Hotel + RoomType
    Task<bool> HotelExistsAsync(int hotelId);
    Task<bool> RoomTypeExistsAsync(int roomTypeId);
    Task<bool> RoomNumberTakenAsync(int hotelId, string roomNumber, int? excludeRoomId);
    Task AddAsync(Room room);
    void Update(Room room);
    void Remove(Room room);
    Task SaveChangesAsync();
}
