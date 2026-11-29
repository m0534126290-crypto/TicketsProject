using Entities;
using פרויקט.Services;

namespace BL
{
    public class EventBl
    {
        // BL פונה ל-DAL
        private readonly EventService _dal = new EventService();

        // R - כל האירועים
        public List<Event> GetAll()
        {
            return _dal.GetAll();
        }

        // R - אירוע אחד לפי מזהה
        public Event? GetById(int id)
        {
            return _dal.GetById(id);
        }

        // C - הוספה
        public Event Add(Event ev)
        {
            return _dal.Add(ev);
        }

        // U - עדכון
        public bool Update(int id, Event ev)
        {
            return _dal.Update(id, ev);
        }

        // D - מחיקה
        public bool Delete(int id)
        {
            return _dal.Delete(id);
        }
    }
}