using AutoMapper;
using DTO;
using Entities;
using פרויקט;

namespace BL
{
    public class UserBl
    {
        private readonly UserService _dal = new UserService();
        private readonly IMapper _mapper = MapperConfig.Mapper;

        // R - כל הלקוחות
        public List<UserDto> GetAll()
        {
            List<User> users = _dal.GetAll();
            return _mapper.Map<List<UserDto>>(users);
        }

        // R - לקוח אחד
        public UserDto? GetById(int id)
        {
            User? user = _dal.GetById(id);
            if (user == null) return null;
            return _mapper.Map<UserDto>(user);
        }

        // C - הוספה (מחזיר null אם תעודת הזהות כבר קיימת)
        public UserDto? Add(UserDto dto)
        {
            User user = _mapper.Map<User>(dto);
            User? created = _dal.Add(user);
            if (created == null) return null;
            return _mapper.Map<UserDto>(created);
        }

        // U - עדכון
        public bool Update(int id, UserDto dto)
        {
            User user = _mapper.Map<User>(dto);
            return _dal.Update(id, user);
        }

        // D - מחיקה
        public bool Delete(int id)
        {
            return _dal.Delete(id);
        }
    }
}