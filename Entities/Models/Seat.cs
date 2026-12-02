using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Seat
    {
        public int Id { get; set; }

        [Required]
        public int SeatNum { get; set; }

        [Required]
        public int LineNum { get; set; }

        [Required]
        [MaxLength(15)]
        public string Location { get; set; } = "";
    }
}
