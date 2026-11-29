using Entities;
using Microsoft.EntityFrameworkCore;

namespace פרויקט
{
    public class UserService
    {
        // R - קריאה: כל הלקוחות
        public List<User> GetAll()
        {
            using var db = new TicketsContext();
            return db.Users.ToList();
        }

        // R - קריאה: לקוח אחד לפי מזהה
        public User? GetById(int id)
        {
            using var db = new TicketsContext();
            return db.Users.Find(id);
        }

        // C - הוספה (מחזיר null אם תעודת הזהות כבר קיימת)
        public User? Add(User user)
        {
            using var db = new TicketsContext();

            if (db.Users.Any(u => u.IdNumber == user.IdNumber))
                return null;

            db.Users.Add(user);
            db.SaveChanges();
            return user;
        }

        // U - עדכון
        public bool Update(int id, User user)
        {
            using var db = new TicketsContext();
            var existing = db.Users.Find(id);
            if (existing == null) return false;

            existing.IdNumber = user.IdNumber;
            existing.FullName = user.FullName;
            existing.Phone = user.Phone;
            existing.Email = user.Email;

            db.SaveChanges();
            return true;
        }

        // D - מחיקה
        public bool Delete(int id)
        {
            using var db = new TicketsContext();
            var existing = db.Users.Find(id);
            if (existing == null) return false;

            db.Users.Remove(existing);
            db.SaveChanges();
            return true;
        }
    }
}
