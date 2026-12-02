using Microsoft.AspNetCore.Mvc;
using DTO;
using BL;

namespace TicketsApi.Controllers
{
    [Route("api/[controller]")]   // הכתובת תהיה: api/Events
    [ApiController]
    public class EventsController : ControllerBase
    {
        // ה-Controller פונה רק ל-BL, ועובד רק עם DTO
        private readonly EventBl _bl = new EventBl();

        // GET api/Events - כל האירועים
        [HttpGet]
        public ActionResult<List<EventDto>> GetAll()
        {
            return _bl.GetAll();
        }

        // GET api/Events/5 - אירוע אחד
        [HttpGet("{id}")]
        public ActionResult<EventDto> GetById(int id)
        {
            var ev = _bl.GetById(id);
            if (ev == null) return NotFound();   // 404 - לא נמצא
            return ev;
        }

        // POST api/Events - הוספת אירוע
        [HttpPost]
        public ActionResult<EventDto> Add(EventDto ev)
        {
            var created = _bl.Add(ev);
            return Ok(created);
        }

        // PUT api/Events/5 - עדכון אירוע
        [HttpPut("{id}")]
        public IActionResult Update(int id, EventDto ev)
        {
            bool ok = _bl.Update(id, ev);
            if (!ok) return NotFound();
            return NoContent();   // 204 - הצליח, אין מה להחזיר
        }

        // DELETE api/Events/5 - מחיקת אירוע
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool ok = _bl.Delete(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}