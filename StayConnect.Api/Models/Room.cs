
namespace StayConnect.Api.Models;

public class Room
{
    public int Id { get; set; }

    public string RoomNumber { get; set; } = string.Empty;

    public int HotelId { get; set; }

    public Hotel Hotel { get; set; } = null!;

    public int RoomTypeId { get; set; }

    public RoomType RoomType { get; set; } = null!;

    public decimal PricePerNight { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Reservation> Reservations { get; set; }
        = new List<Reservation>();
}
