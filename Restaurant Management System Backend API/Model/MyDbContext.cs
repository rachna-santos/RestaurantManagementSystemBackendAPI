using Microsoft.EntityFrameworkCore;

namespace Restaurant_Management_System_Backend_API.Model
{
    public class MyDbContext : DbContext
    {

        public MyDbContext(DbContextOptions<MyDbContext> options): base(options)
        {
        }
        public DbSet<Tables> Tables { get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<Reservations> Reservations { get; set; }
        public DbSet<Inventory> Inventory { get; set; }
        public DbSet<OrderItems> OrderItems { get; set; }
        public DbSet<MenuItems> Menu { get; set; }
    }

}
