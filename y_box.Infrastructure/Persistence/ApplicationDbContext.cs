using Microsoft.EntityFrameworkCore;
using y_box.Domain.Entities;

namespace y_box.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<Processor> Processor { get; set; }
        public DbSet<VideoCard> VideoCard { get; set; }
        public DbSet<Disk> Disk { get; set; }
        public DbSet<Case> Case { get; set; }
        public DbSet<Charger> Charger { get; set; }
        public DbSet<Motherboard> Motherboard { get; set; }
        public DbSet<Cooling> Cooling { get; set; }
        public DbSet<PC> PC { get; set; }
        public DbSet<RAM> RAM { get; set; }
        public DbSet<Cart> Cart { get; set; }
    }
}