using StayConnect.Api.Models;

namespace StayConnect.Api.Repositories;

public interface IReservationRepository
{
    Task<List<Reservation>> GetAllAsync(string? status);
    Task<Reservation?> GetByIdAsync(int id);       // tracked, for update/delete
    Task<Reservation?> GetDetailsAsync(int id);    // read-only, includes Room + Hotel
    Task<Room?> GetRoomAsync(int roomId);
    Task<bool> HasOverlapAsync(
        int roomId, DateOnly checkIn, DateOnly checkOut, int? excludeReservationId);
    Task AddAsync(Reservation reservation);
    void Update(Reservation reservation);
    void Remove(Reservation reservation);
    Task SaveChangesAsync();
}
