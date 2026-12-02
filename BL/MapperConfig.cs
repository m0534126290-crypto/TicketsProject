using AutoMapper;

namespace BL
{
    // מחזיק מופע אחד של ה-Mapper, שכל מחלקות ה-BL משתמשות בו
    public static class MapperConfig
    {
        public static readonly IMapper Mapper =
            new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>())
                .CreateMapper();
    }
}