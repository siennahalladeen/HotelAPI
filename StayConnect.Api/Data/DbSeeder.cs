
using Microsoft.EntityFrameworkCore;
using StayConnect.Api.Models;

namespace StayConnect.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(StayConnectDbContext db)
    {
        await db.Database.MigrateAsync();

        if (await db.Hotels.AnyAsync())
            return;

        var standard = new RoomType
        {
            Name = "Standard",
            Description = "Comfortable room for two guests",
            MaxGuests = 2
        };

        var deluxe = new RoomType
        {
            Name = "Deluxe",
            Description = "Spacious room with upgraded amenities",
            MaxGuests = 3
        };

        var suite = new RoomType
        {
            Name = "Suite",
            Description = "Premium suite for families",
            MaxGuests = 4
        };

        var toronto = new Hotel
        {
            Name = "StayConnect Toronto",
            City = "Toronto",
            Country = "Canada",
            Address = "100 King Street West",
            Description = "Downtown hotel in Toronto"
        };

        var vancouver = new Hotel
        {
            Name = "StayConnect Vancouver",
            City = "Vancouver",
            Country = "Canada",
            Address = "200 Granville Street",
            Description = "Hotel in downtown Vancouver"
        };

        var montreal = new Hotel
        {
            Name = "StayConnect Montreal",
            City = "Montreal",
            Country = "Canada",
            Address = "300 Rue Sainte-Catherine",
            Description = "Hotel in central Montreal"
        };

        db.RoomTypes.AddRange(standard, deluxe, suite);
        db.Hotels.AddRange(toronto, vancouver, montreal);

        db.Rooms.AddRange(
            new Room
            {
                Hotel = toronto,
                RoomType = standard,
                RoomNumber = "101",
                PricePerNight = 129.99m
            },
            new Room
            {
                Hotel = toronto,
                RoomType = deluxe,
                RoomNumber = "201",
                PricePerNight = 189.99m
            },
            new Room
            {
                Hotel = toronto,
                RoomType = suite,
                RoomNumber = "301",
                PricePerNight = 279.99m
            },
            new Room
            {
                Hotel = vancouver,
                RoomType = standard,
                RoomNumber = "101",
                PricePerNight = 149.99m
            },
            new Room
            {
                Hotel = vancouver,
                RoomType = deluxe,
                RoomNumber = "201",
                PricePerNight = 209.99m
            },
            new Room
            {
                Hotel = montreal,
                RoomType = standard,
                RoomNumber = "101",
                PricePerNight = 119.99m
            },
            new Room
            {
                Hotel = montreal,
                RoomType = suite,
                RoomNumber = "301",
                PricePerNight = 249.99m
            }
        );

        await db.SaveChangesAsync();
    }
}
