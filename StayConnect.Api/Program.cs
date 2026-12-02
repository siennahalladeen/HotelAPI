using Microsoft.EntityFrameworkCore;
using StayConnect.Api.Data;
using StayConnect.Api.Mapping;
using StayConnect.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// SQL Server (Amazon RDS)
builder.Services.AddDbContext<StayConnectDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Repository pattern
builder.Services.AddScoped<IHotelRepository, HotelRepository>();
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();

// AutoMapper
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

// OpenAPI 3.0 for Google Apigee
builder.Services.AddOpenApi("v1", options =>
{
    options.OpenApiVersion =
        Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Initialize and seed the development database
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider
        .GetRequiredService<StayConnectDbContext>();

    await DbSeeder.SeedAsync(db);
}

// Configure HTTPS when deploying
// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();