using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTrack.Core.Entities;


namespace TruckTrack.Infra.Data.Configurations
{
   public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);
            builder.Property(u => u.FullName)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(u => u.Email)
                   .IsRequired()
                   .HasMaxLength(254);

            builder.HasIndex(u => u.Email)
                   .IsUnique();

            builder.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(u => u.PhoneNumber)
                   .IsRequired()
                   .HasMaxLength(30);

            builder.Property(u => u.PhotoUrl)
                .IsRequired (false)
                 .HasMaxLength(500);

            builder.Property(u => u.LicenceNumber)
                .IsRequired(false)
                .HasMaxLength(50);

            builder.Property(u => u.LicenceExpiry)
              .HasColumnType("date");


            builder.Property(u => u.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(u => u.MustChangePassword)
               .IsRequired()
               .HasDefaultValue(true);
        }
    }
}
