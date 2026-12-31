using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.Entities;

namespace TruckTrack.Infra.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options):DbContext(options)
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Truck> Trucks => Set<Truck>();
        public DbSet<Zone> Zones => Set<Zone>();
        public DbSet<Trip> Trips => Set<Trip>();
        public DbSet<TripStop> TripStops => Set<TripStop>();
        public DbSet<LocationPing> LocationPings => Set<LocationPing>();
        public DbSet<Alert> Alerts => Set<Alert>();
        public DbSet<Notification> Notifications => Set<Notification>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
