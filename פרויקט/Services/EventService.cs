using Microsoft.EntityFrameworkCore;
using Entities;

namespace פרויקט.Services
{
    public class EventService
    {
        // R - קריאה: כל האירועים
        public List<Event> GetAll()
        {
            using var db = new TicketsContext();
            return db.Events.ToList();
        }

        // R - קריאה: אירוע אחד לפי מזהה
        public Event? GetById(int id)
        {
            using var db = new TicketsContext();
            return db.Events.Find(id);
        }

        // C - הוספה
        public Event Add(Event ev)
        {
            using var db = new TicketsContext();
            db.Events.Add(ev);
            db.SaveChanges();
            return ev;
        }

        // U - עדכון
        public bool Update(int id, Event ev)
        {
            using var db = new TicketsContext();
            var existing = db.Events.Find(id);
            if (existing == null) return false;

            existing.Title = ev.Title;
            existing.Description = ev.Description;
            existing.EventDate = ev.EventDate;
            existing.BasePrice = ev.BasePrice;
            existing.SaleOpenDate = ev.SaleOpenDate;

            db.SaveChanges();
            return true;
        }

        // D - מחיקה
        public bool Delete(int id)
        {
            using var db = new TicketsContext();
            var existing = db.Events.Find(id);
            if (existing == null) return false;

            db.Events.Remove(existing);
            db.SaveChanges();
            return true;
        }
    }
}