
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;

namespace TruckTrack.Infra.Data.Configurations
{
    public class TruckConfiguration
        : IEntityTypeConfiguration<Truck>
    {
        public void Configure(EntityTypeBuilder<Truck> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.PlateNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasIndex(t => t.PlateNumber)
                .IsUnique();

            builder.Property(t => t.Model)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(t => t.CapacityTons)
                .HasPrecision(10, 2);

            builder.Property(t => t.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired()
                .HasDefaultValue(TruckStatus.Available);

            builder.Property(t => t.PhotoUrl)
                .HasMaxLength(500);

            builder.HasMany(t => t.Trips)
                .WithOne(trip => trip.Truck)
                .HasForeignKey(trip => trip.TruckId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
