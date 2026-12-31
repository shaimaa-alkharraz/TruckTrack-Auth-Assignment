using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;

namespace TruckTrack.Infra.Data.Configurations;

public class AlertConfiguration : IEntityTypeConfiguration<Alert>
{
    public void Configure(EntityTypeBuilder<Alert> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Type)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(a => a.Message)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(a => a.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(AlertStatus.Open)
            .IsRequired();

        builder.Property(a => a.CreatedAt)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(a => a.ResolutionNote)
            .HasMaxLength(1000)
            .IsRequired(false);

        builder.HasOne(a => a.Trip)
            .WithMany(t => t.Alerts)
            .HasForeignKey(a => a.TripId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.HandledBy)
            .WithMany(u => u.HandledAlerts)
            .HasForeignKey(a => a.HandledById)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => new { a.TripId, a.Type, a.Status, a.CreatedAt });
        builder.HasIndex(a => a.Status);

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "CK_Alert_Resolved_Note",
                "\"Status\" <> 'Resolved' OR \"ResolutionNote\" IS NOT NULL");

            table.HasCheckConstraint(
                "CK_Alert_Handled",
                "\"Status\" = 'Open' OR \"HandledById\" IS NOT NULL");
        });
    }
}