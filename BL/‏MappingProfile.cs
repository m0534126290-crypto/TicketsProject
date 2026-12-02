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

            // שינוי 2: שדה מחושב - Display נבנה מהשורה והמקום
            CreateMap<Seat, SeatDto>()
                .ForMember(dest => dest.Display,
                           opt => opt.MapFrom(src => "שורה " + src.LineNum + ", מקום " + src.SeatNum));

            CreateMap<SeatDto, Seat>();   // בכיוון ההפוך אין Display בישות, אז הוא פשוט לא מועתק

            // שינוי 1: השם בישות FullName, וב-DTO הוא Name
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FullName));

            CreateMap<UserDto, User>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.Name));
        }
    }
}