using System.ComponentModel.DataAnnotations;

namespace StayConnect.Api.Dtos;

public class ReservationReadDto
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public string HotelName { get; set; } = string.Empty;
    public string GuestName { get; set; } = string.Empty;
    public string GuestEmail { get; set; } = string.Empty;
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

// POST: TotalPrice and Status are set by the server
public class ReservationCreateDto
{
    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }

    [Required, StringLength(150)]
    public string GuestName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string GuestEmail { get; set; } = string.Empty;

    [Required]
    public DateOnly CheckInDate { get; set; }

    [Required]
    public DateOnly CheckOutDate { get; set; }
}

public class ReservationUpdateDto
{
    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }

    [Required, StringLength(150)]
    public string GuestName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string GuestEmail { get; set; } = string.Empty;

    [Required]
    public DateOnly CheckInDate { get; set; }

    [Required]
    public DateOnly CheckOutDate { get; set; }

    [Required, RegularExpression("^(Confirmed|Cancelled|Completed)$",
        ErrorMessage = "Status must be Confirmed, Cancelled or Completed.")]
    public string Status { get; set; } = "Confirmed";
}

public class ReservationPatchDto
{
    [StringLength(150, MinimumLength = 1)]
    public string? GuestName { get; set; }

    [EmailAddress, StringLength(200)]
    public string? GuestEmail { get; set; }

    public DateOnly? CheckInDate { get; set; }

    public DateOnly? CheckOutDate { get; set; }

    [RegularExpression("^(Confirmed|Cancelled|Completed)$",
        ErrorMessage = "Status must be Confirmed, Cancelled or Completed.")]
    public string? Status { get; set; }
}
