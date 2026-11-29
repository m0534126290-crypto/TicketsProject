using Microsoft.EntityFrameworkCore;
using Entities;

namespace פרויקט
{
    public class SeatService
    {
        // R - קריאה: כל המקומות
        public List<Seat> GetAll()
        {
            using var db = new TicketsContext();
            return db.Seats.ToList();
        }

        // R - קריאה: מקום אחד לפי מזהה
        public Seat? GetById(int id)
        {
            using var db = new TicketsContext();
            return db.Seats.Find(id);
        }

        // C - הוספה
        public Seat Add(Seat seat)
        {
            using var db = new TicketsContext();
            db.Seats.Add(seat);
            db.SaveChanges();
            return seat;
        }

        // U - עדכון
        public bool Update(int id, Seat seat)
        {
            using var db = new TicketsContext();
            var existing = db.Seats.Find(id);
            if (existing == null) return false;

            existing.SeatNum = seat.SeatNum;
            existing.LineNum = seat.LineNum;
            existing.Location = seat.Location;

            db.SaveChanges();
            return true;
        }

        // D - מחיקה
        public bool Delete(int id)
        {
            using var db = new TicketsContext();
            var existing = db.Seats.Find(id);
            if (existing == null) return false;

            db.Seats.Remove(existing);
            db.SaveChanges();
            return true;
        }
    }
}