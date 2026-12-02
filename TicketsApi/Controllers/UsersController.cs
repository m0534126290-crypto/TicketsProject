using Microsoft.AspNetCore.Mvc;
using DTO;
using BL;

namespace TicketsApi.Controllers
{
    [Route("api/[controller]")]   // הכתובת תהיה: api/Users
    [ApiController]
    public class UsersController : ControllerBase
    {
        // ה-Controller פונה רק ל-BL, ועובד רק עם DTO
        private readonly UserBl _bl = new UserBl();

        // GET api/Users - כל הלקוחות
        [HttpGet]
        public ActionResult<List<UserDto>> GetAll()
        {
            return _bl.GetAll();
        }

        // GET api/Users/5 - לקוח אחד
        [HttpGet("{id}")]
        public ActionResult<UserDto> GetById(int id)
        {
            var user = _bl.GetById(id);
            if (user == null) return NotFound();
            return user;
        }

        // POST api/Users - הוספת לקוח
        [HttpPost]
        public ActionResult<UserDto> Add(UserDto user)
        {
            var created = _bl.Add(user);
            if (created == null) return Conflict("תעודת הזהות כבר רשומה במערכת");   // 409
            return Ok(created);
        }

        // PUT api/Users/5 - עדכון לקוח
        [HttpPut("{id}")]
        public IActionResult Update(int id, UserDto user)
        {
            bool ok = _bl.Update(id, user);
            if (!ok) return NotFound();
            return NoContent();
        }

        // DELETE api/Users/5 - מחיקת לקוח
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool ok = _bl.Delete(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}