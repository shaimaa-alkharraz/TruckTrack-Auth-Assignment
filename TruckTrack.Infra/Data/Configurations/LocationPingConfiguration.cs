using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTrack.Core.Entities;

namespace TruckTrack.Infra.Data.Configurations;

public class LocationPingConfiguration : IEntityTypeConfiguration<LocationPing>
{
    public void Configure(EntityTypeBuilder<LocationPing> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.RecordedAt)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.HasOne(p => p.Trip)
            .WithMany(t => t.LocationPings)
            .HasForeignKey(p => p.TripId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => new { p.TripId, p.RecordedAt });

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "CK_Ping_Latitude",
                "\"Latitude\" BETWEEN -90 AND 90");

            table.HasCheckConstraint(
                "CK_Ping_Longitude",
                "\"Longitude\" BETWEEN -180 AND 180");

            table.HasCheckConstraint(
                "CK_Ping_Speed",
                "\"SpeedKmh\" >= 0 AND \"SpeedKmh\" < 'Infinity'::double precision");
        });
    }
}