using System.ComponentModel.DataAnnotations;

namespace StayConnect.Api.Dtos;

// Returned by GET / POST / PUT / PATCH (same shape your GetRooms already returned)
public class RoomReadDto
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public int HotelId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string RoomType { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public bool IsActive { get; set; }
}

// Returned by GET /rooms/availability (same shape your endpoint already returned)
public class RoomAvailabilityDto
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public int HotelId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string RoomType { get; set; } = string.Empty;
    public int MaxGuests { get; set; }
    public decimal PricePerNight { get; set; }
}

public class RoomCreateDto
{
    [Required, StringLength(20)]
    public string RoomNumber { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int HotelId { get; set; }

    [Range(1, int.MaxValue)]
    public int RoomTypeId { get; set; }

    [Range(typeof(decimal), "0.01", "100000")]
    public decimal PricePerNight { get; set; }

    public bool IsActive { get; set; } = true;
}

public class RoomUpdateDto
{
    [Required, StringLength(20)]
    public string RoomNumber { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int HotelId { get; set; }

    [Range(1, int.MaxValue)]
    public int RoomTypeId { get; set; }

    [Range(typeof(decimal), "0.01", "100000")]
    public decimal PricePerNight { get; set; }

    public bool IsActive { get; set; }
}

// PATCH: a room cannot move to another hotel, so HotelId is not patchable
public class RoomPatchDto
{
    [StringLength(20, MinimumLength = 1)]
    public string? RoomNumber { get; set; }

    [Range(1, int.MaxValue)]
    public int? RoomTypeId { get; set; }

    [Range(typeof(decimal), "0.01", "100000")]
    public decimal? PricePerNight { get; set; }

    public bool? IsActive { get; set; }
}
