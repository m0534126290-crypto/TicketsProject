using Entities;
using פרויקט;

namespace BL
{
    public class UserBl
    {
        // BL פונה ל-DAL
        private readonly UserService _dal = new UserService();

        // R - כל הלקוחות
        public List<User> GetAll()
        {
            return _dal.GetAll();
        }

        // R - לקוח אחד לפי מזהה
        public User? GetById(int id)
        {
            return _dal.GetById(id);
        }

        // C - הוספה (מחזיר null אם תעודת הזהות כבר קיימת)
        public User? Add(User user)
        {
            return _dal.Add(user);
        }

        // U - עדכון
        public bool Update(int id, User user)
        {
            return _dal.Update(id, user);
        }

        // D - מחיקה
        public bool Delete(int id)
        {
            return _dal.Delete(id);
        }
    }
}
