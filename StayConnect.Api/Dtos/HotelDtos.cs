using System.ComponentModel.DataAnnotations;

namespace StayConnect.Api.Dtos;

// Returned by GET / POST / PUT / PATCH
public class HotelReadDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int RoomCount { get; set; }
}

// Body of POST
public class HotelCreateDto
{
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Country { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string Address { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }
}

// Body of PUT (full replacement)
public class HotelUpdateDto
{
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Country { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string Address { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }
}

// Body of PATCH (only send the fields you want to change)
public class HotelPatchDto
{
    [StringLength(200, MinimumLength = 1)]
    public string? Name { get; set; }

    [StringLength(100, MinimumLength = 1)]
    public string? City { get; set; }

    [StringLength(100, MinimumLength = 1)]
    public string? Country { get; set; }

    [StringLength(300, MinimumLength = 1)]
    public string? Address { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }
}
