using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Entities
{
    public class Order
    {
        public int Id { get; set; }
        
        public int UserId { get; set; }
        public virtual User? User { get; set; }

        public int EventId { get; set; }

        public virtual Event? Event { get; set; }
        public int SeatId { get; set; } //קוד כסא

        public virtual Seat? Seat { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalPrice { get; set; }

        [MaxLength(20)]
        public string Status { get; set; } = "Pending";   // Pending = שמור, Paid = שולם

        public DateTime? ExpiresAt { get; set; } = DateTime.Now.AddMinutes(10);
    }
}
