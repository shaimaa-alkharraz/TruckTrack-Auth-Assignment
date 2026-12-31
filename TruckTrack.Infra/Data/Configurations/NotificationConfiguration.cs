using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTrack.Core.Entities;

namespace TruckTrack.Infra.Data.Configurations
{
    public class NotificationConfiguration:IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.HasKey(n => n.Id);

            builder.Property(n=>n.Title)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(n => n.Message)
               .IsRequired()
               .HasMaxLength(500);

            builder.Property(n => n.Link)
               .HasMaxLength(300);

            builder.Property(n => n.IsRead)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(n => n.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            builder.HasIndex(n => new { n.UserId, n.IsRead });

            builder.HasIndex(n => new { n.UserId, n.CreatedAt });
        }
    }
}
