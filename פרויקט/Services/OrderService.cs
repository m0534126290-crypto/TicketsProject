using Microsoft.EntityFrameworkCore;
using Entities;

namespace פרויקט
{
    public class OrderService
    {
        // R - קריאה: כל ההזמנות
        public List<Order> GetAll()
        {
            using var db = new TicketsContext();
            return db.Orders.ToList();
        }

        // R - קריאה: הזמנה אחת לפי מזהה
        public Order? GetById(int id)
        {
            using var db = new TicketsContext();
            return db.Orders.Find(id);
        }

        // C - הוספה (מחזיר null אם המקום כבר תפוס לאותו אירוע)
        public Order? Add(Order order)
        {
            using var db = new TicketsContext();

            // קודם מוחקים שמירות של 10 דקות שפג תוקפן
            var expired = db.Orders.Where(o => o.Status == "Pending" && o.ExpiresAt < DateTime.Now);
            db.Orders.RemoveRange(expired);
            db.SaveChanges();

            // בודקים שהמקום פנוי לאירוע הזה
            bool taken = db.Orders.Any(o => o.EventId == order.EventId && o.SeatId == order.SeatId);
            if (taken) return null;

            db.Orders.Add(order);
            db.SaveChanges();
            return order;
        }

        // U - עדכון (למשל: מעבר מ"שמור" ל"שולם")
        public bool Update(int id, Order order)
        {
            using var db = new TicketsContext();
            var existing = db.Orders.Find(id);
            if (existing == null) return false;

            existing.UserId = order.UserId;
            existing.EventId = order.EventId;
            existing.SeatId = order.SeatId;
            existing.TotalPrice = order.TotalPrice;
            existing.Status = order.Status;
            existing.ExpiresAt = order.ExpiresAt;

            db.SaveChanges();
            return true;
        }

        // D - מחיקה (ביטול הזמנה)
        public bool Delete(int id)
        {
            using var db = new TicketsContext();
            var existing = db.Orders.Find(id);
            if (existing == null) return false;

            db.Orders.Remove(existing);
            db.SaveChanges();
            return true;
        }
    }
}