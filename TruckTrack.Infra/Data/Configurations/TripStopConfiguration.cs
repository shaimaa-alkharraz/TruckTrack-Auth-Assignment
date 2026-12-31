using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTrack.Core.Entities;

namespace TruckTrack.Infra.Data.Configurations
{
    public class TripStopConfiguration : IEntityTypeConfiguration<TripStop>
    {
        public void Configure(EntityTypeBuilder<TripStop> builder)
        {
            builder.HasKey(t => new { t.TripId, t.ZoneId });

            builder.HasIndex(t => new { t.TripId, t.Sequence })
                .IsUnique();

            builder.Property(t => t.Sequence)
                .IsRequired();

            builder.Property(t => t.ReceiverName)
                .HasMaxLength(150);

            builder.Property(t => t.PodPhotoUrl)
              .HasMaxLength(500);

            builder.ToTable(t => t.HasCheckConstraint("CK_TripStop_Sequence", "\"Sequence\" > 0"));

            builder.ToTable(t => t.HasCheckConstraint("CK_TripStop_Pod", "(\"ReceiverName\" IS NULL) = (\"PodPhotoUrl\" IS NULL)"));

            builder.HasOne(t => t.Trip)
                .WithMany(s => s.Stops)
                .HasForeignKey(t => t.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(t => t.Zone)
                .WithMany(s => s.TripStops)
                .HasForeignKey(t => t.ZoneId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
