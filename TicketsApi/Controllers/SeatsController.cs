using Microsoft.AspNetCore.Mvc;
using DTO;
using BL;

namespace TicketsApi.Controllers
{
    [Route("api/[controller]")]   // הכתובת תהיה: api/Seats
    [ApiController]
    public class SeatsController : ControllerBase
    {
        // ה-Controller פונה רק ל-BL, ועובד רק עם DTO
        private readonly SeatBl _bl = new SeatBl();

        // GET api/Seats - כל המקומות
        [HttpGet]
        public ActionResult<List<SeatDto>> GetAll()
        {
            return _bl.GetAll();
        }

        // GET api/Seats/5 - מקום אחד
        [HttpGet("{id}")]
        public ActionResult<SeatDto> GetById(int id)
        {
            var seat = _bl.GetById(id);
            if (seat == null) return NotFound();
            return seat;
        }

        // POST api/Seats - הוספת מקום
        [HttpPost]
        public ActionResult<SeatDto> Add(SeatDto seat)
        {
            var created = _bl.Add(seat);
            return Ok(created);
        }

        // PUT api/Seats/5 - עדכון מקום
        [HttpPut("{id}")]
        public IActionResult Update(int id, SeatDto seat)
        {
            bool ok = _bl.Update(id, seat);
            if (!ok) return NotFound();
            return NoContent();
        }

        // DELETE api/Seats/5 - מחיקת מקום
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool ok = _bl.Delete(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}