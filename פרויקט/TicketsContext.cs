using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Entities;

namespace פרויקט
{
    public class TicketsContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=TicketsDB;Integrated Security=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // אי אפשר לרשום אותה תעודת זהות פעמיים
            modelBuilder.Entity<User>().HasIndex(u => u.IdNumber).IsUnique();

            // אי אפשר למכור אותו מקום פעמיים לאותו אירוע
            modelBuilder.Entity<Order>().HasIndex(o => new { o.EventId, o.SeatId }).IsUnique();
        }
    }
}
