using DeviceLog.Infrastructure.Identity.Supply;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeviceLog.Infrastructure.Configurations
{
    /// <summary>
    /// Configures the <see cref="DeviceEntity"/> table schema, constraints, and relationships.
    /// </summary>
    public class DeviceEntityConfiguration : IEntityTypeConfiguration<DeviceEntity>
    {
        public void Configure(EntityTypeBuilder<DeviceEntity> builder)
        {
            builder.ToTable("Devices");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Ip)
                .IsRequired()
                .HasMaxLength(45);

            builder.Property(x => x.Location)
                .HasMaxLength(200);

            builder.Property(x => x.IsOnline)
                .HasDefaultValue(false);

            builder.Property(x => x.IsMonitoringEnabled)
                .HasDefaultValue(true);

            builder.HasOne(x => x.User)
                .WithMany(u => u.Devices)
                .HasForeignKey(x => x.UserId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
            
            builder.HasIndex(x => x.UserId);
            builder.HasIndex(x => x.Ip).IsUnique();
        }
    }
}
