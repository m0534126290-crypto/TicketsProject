using Microsoft.AspNetCore.Mvc;
using DTO;
using BL;

namespace TicketsApi.Controllers
{
    [Route("api/[controller]")]   // הכתובת תהיה: api/Orders
    [ApiController]
    public class OrdersController : ControllerBase
    {
        // ה-Controller פונה רק ל-BL, ועובד רק עם DTO
        private readonly OrderBl _bl = new OrderBl();

        // GET api/Orders - כל ההזמנות
        [HttpGet]
        public ActionResult<List<OrderDto>> GetAll()
        {
            return _bl.GetAll();
        }

        // GET api/Orders/5 - הזמנה אחת
        [HttpGet("{id}")]
        public ActionResult<OrderDto> GetById(int id)
        {
            var order = _bl.GetById(id);
            if (order == null) return NotFound();
            return order;
        }

        // POST api/Orders - הזמנה חדשה (שמירת מקום)
        [HttpPost]
        public ActionResult<OrderDto> Add(OrderDto order)
        {
            var created = _bl.Add(order);
            if (created == null) return Conflict("המקום כבר תפוס לאירוע הזה");   // 409
            return Ok(created);
        }

        // PUT api/Orders/5 - עדכון הזמנה (למשל: מעבר ל"שולם")
        [HttpPut("{id}")]
        public IActionResult Update(int id, OrderDto order)
        {
            bool ok = _bl.Update(id, order);
            if (!ok) return NotFound();
            return NoContent();
        }

        // DELETE api/Orders/5 - ביטול הזמנה
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool ok = _bl.Delete(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}