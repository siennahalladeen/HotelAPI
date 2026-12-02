using AutoMapper;
using StayConnect.Api.Dtos;
using StayConnect.Api.Models;

namespace StayConnect.Api.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Condition used by every PATCH map: only copy values the client actually sent
        // (a null in the patch DTO means "leave this field alone").

        // ---------- Hotels ----------
        CreateMap<Hotel, HotelReadDto>()
            .ForMember(d => d.RoomCount, o => o.MapFrom(s => s.Rooms.Count));
        CreateMap<HotelCreateDto, Hotel>();
        CreateMap<HotelUpdateDto, Hotel>();
        CreateMap<HotelPatchDto, Hotel>()
            .ForAllMembers(o => o.Condition((src, dest, srcMember) => srcMember != null));

        // ---------- Rooms ----------
        CreateMap<Room, RoomReadDto>()
            .ForMember(d => d.HotelName, o => o.MapFrom(s => s.Hotel.Name))
            .ForMember(d => d.RoomType, o => o.MapFrom(s => s.RoomType.Name));
        CreateMap<Room, RoomAvailabilityDto>()
            .ForMember(d => d.HotelName, o => o.MapFrom(s => s.Hotel.Name))
            .ForMember(d => d.RoomType, o => o.MapFrom(s => s.RoomType.Name))
            .ForMember(d => d.MaxGuests, o => o.MapFrom(s => s.RoomType.MaxGuests));
        CreateMap<RoomCreateDto, Room>();
        CreateMap<RoomUpdateDto, Room>();
        CreateMap<RoomPatchDto, Room>()
            .ForAllMembers(o => o.Condition((src, dest, srcMember) => srcMember != null));

        // ---------- Reservations ----------
        CreateMap<Reservation, ReservationReadDto>()
            .ForMember(d => d.RoomNumber, o => o.MapFrom(s => s.Room.RoomNumber))
            .ForMember(d => d.HotelName, o => o.MapFrom(s => s.Room.Hotel.Name));
        CreateMap<ReservationCreateDto, Reservation>();
        CreateMap<ReservationUpdateDto, Reservation>();
        CreateMap<ReservationPatchDto, Reservation>()
            .ForAllMembers(o => o.Condition((src, dest, srcMember) => srcMember != null));
    }
}
