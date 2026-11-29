using Entities;
using פרויקט;

namespace BL
{
    public class SeatBl
    {
        // BL פונה ל-DAL
        private readonly SeatService _dal = new SeatService();

        // R - כל המקומות
        public List<Seat> GetAll()
        {
            return _dal.GetAll();
        }

        // R - מקום אחד לפי מזהה
        public Seat? GetById(int id)
        {
            return _dal.GetById(id);
        }

        // C - הוספה
        public Seat Add(Seat seat)
        {
            return _dal.Add(seat);
        }

        // U - עדכון
        public bool Update(int id, Seat seat)
        {
            return _dal.Update(id, seat);
        }

        // D - מחיקה
        public bool Delete(int id)
        {
            return _dal.Delete(id);
        }
    }
}