
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;

namespace TruckTrack.Infra.Data.Configurations
{
    public class ZoneConfiguration
        : IEntityTypeConfiguration<Zone>
    {
        public void Configure(EntityTypeBuilder<Zone> builder)
        {
            builder.HasKey(z => z.Id);

            builder.Property(z => z.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(z => z.Type)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired()
                .HasDefaultValue(ZoneType.Delivery);

            builder.Property(z => z.Latitude)
                .IsRequired();

            builder.Property(z => z.Longitude)
                .IsRequired();

            builder.Property(z => z.RadiusMeters)
                .IsRequired();

            builder.HasOne(z => z.Customer)
                .WithMany(c => c.Zones)
                .HasForeignKey(z => z.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(z => z.TripStops)
                .WithOne(ts => ts.Zone)
                .HasForeignKey(ts => ts.ZoneId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Zone_Customer_Type",
                    "(\"Type\" = 'Delivery' AND \"CustomerId\" IS NOT NULL) OR " +
                    "(\"Type\" IN ('Warehouse', 'Restricted') AND \"CustomerId\" IS NULL)"
                );
            });
        }
    }
}
