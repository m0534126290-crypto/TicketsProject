using AutoMapper;
using DTO;
using Entities;

namespace BL
{
    // כאן מגדירים ל-AutoMapper אילו מחלקות להמיר זו לזו
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ReverseMap = המרה לשני הכיוונים: Entity -> Dto וגם Dto -> Entity
            CreateMap<Event, EventDto>().ReverseMap();
            CreateMap<Order, OrderDto>().ReverseMap();
            CreateMap<Seat, SeatDto>().ReverseMap();
            CreateMap<User, UserDto>().ReverseMap();
        }
    }
}