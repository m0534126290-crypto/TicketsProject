using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Event
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Title { get; set; } = "";

        public string? Description { get; set; }//לאירוע מותר להיות בלי תיאור

        public DateTime EventDate { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal BasePrice { get; set; }

        public DateTime SaleOpenDate { get; set; }   

        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
