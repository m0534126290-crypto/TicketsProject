using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class User
    {
        public int Id { get; set; }       

        [Required]
        [MaxLength(9)]
        public string IdNumber { get; set; } = "";

        [Required]
        [MaxLength(50)]
        public string FullName { get; set; } = "";

        [Required]
        [MaxLength(15)]
        public string Phone { get; set; } = "";

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = "";

        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
