using AutoMapper;
using DTO;
using Entities;
using פרויקט.Services;

namespace BL
{
    public class EventBl
    {
        private readonly EventService _dal = new EventService();
        private readonly IMapper _mapper = MapperConfig.Mapper;

        // R - כל האירועים: ממירים רשימת Event לרשימת EventDto
        public List<EventDto> GetAll()
        {
            List<Event> events = _dal.GetAll();
            return _mapper.Map<List<EventDto>>(events);
        }

        // R - אירוע אחד
        public EventDto? GetById(int id)
        {
            Event? ev = _dal.GetById(id);
            if (ev == null) return null;
            return _mapper.Map<EventDto>(ev);
        }

        // C - הוספה: Dto -> Entity, שומרים, ומחזירים Entity -> Dto
        public EventDto Add(EventDto dto)
        {
            Event ev = _mapper.Map<Event>(dto);
            Event created = _dal.Add(ev);
            return _mapper.Map<EventDto>(created);
        }

        // U - עדכון
        public bool Update(int id, EventDto dto)
        {
            Event ev = _mapper.Map<Event>(dto);
            return _dal.Update(id, ev);
        }

        // D - מחיקה (אין מה להמיר, רק מזהה)
        public bool Delete(int id)
        {
            return _dal.Delete(id);
        }
    }
}