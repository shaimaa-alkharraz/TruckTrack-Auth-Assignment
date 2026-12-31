using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;

namespace TruckTrack.Infra.Data.Configurations
{
    public class TripConfiguration : IEntityTypeConfiguration<Trip>
    {
        public void Configure(EntityTypeBuilder<Trip> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Reference).IsRequired().HasMaxLength(30);
            builder.Property(t => t.CustomerName).IsRequired().HasMaxLength(200);
            builder.Property(t => t.CustomerPhone).IsRequired().HasMaxLength(30);
            builder.Property(t => t.CustomerEmail).IsRequired().HasMaxLength(254);
            builder.Property(t => t.PlannedStart).IsRequired();
            builder.Property(t => t.ExpectedArrival).IsRequired();
            builder.Property(t => t.Status).IsRequired().HasMaxLength(20)
                .HasConversion<string>()
                .HasDefaultValue(TripStatus.Planned);
            builder.Property(t => t.TrackingToken).IsRequired().HasMaxLength(64);
            builder.Property(t => t.CancelReason).HasMaxLength(500);

            // Indexes
            builder.HasIndex(t => t.Reference).IsUnique();
            builder.HasIndex(t => t.TrackingToken).IsUnique();
            builder.HasIndex(t => t.Status);
            builder.HasIndex(t => t.CustomerId);
            builder.HasIndex(t => t.TruckId);
            builder.HasIndex(t => t.DriverId);
            builder.HasIndex(t => t.PlannedStart);

            // Relationships
            builder.HasOne(t => t.Customer)
                .WithMany(c => c.Trips)
                .HasForeignKey(t => t.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Truck)
                .WithMany(tr => tr.Trips)
                .HasForeignKey(t => t.TruckId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Driver)
                .WithMany(u => u.DriverTrips)
                .HasForeignKey(t => t.DriverId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(t => t.Stops)
                .WithOne(s => s.Trip)
                .HasForeignKey(s => s.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(t => t.LocationPings)
                .WithOne(p => p.Trip)
                .HasForeignKey(p => p.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(t => t.Alerts)
                .WithOne(a => a.Trip)
                .HasForeignKey(a => a.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            // Check constraints
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Trip_Dates",
                    "\"ExpectedArrival\" > \"PlannedStart\"");
                t.HasCheckConstraint("CK_Trip_Cancel_Reason",
                    "\"Status\" <> 'Cancelled' OR \"CancelReason\" IS NOT NULL");
                t.HasCheckConstraint("CK_Trip_Assigned",
                    "\"Status\" IN ('Planned','Cancelled') OR (\"TruckId\" IS NOT NULL AND \"DriverId\" IS NOT NULL)");
            });
        }
    }
}