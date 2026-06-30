using DeviceLog.Infrastructure.Identity.Supply;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeviceLog.Infrastructure.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<UserEntity>
    {
        public void Configure(EntityTypeBuilder<UserEntity> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.AppUser)
                    .WithOne(u => u.Customer)
                    .HasForeignKey<UserEntity>(c => c.AppUserId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Devices)
                   .WithOne(o => o.User)
                   .HasForeignKey(o => o.UserId)
                   .IsRequired(false);

            builder.HasIndex(c => c.Name)
                   .IsUnique();
        }
    }
}
