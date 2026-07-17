using DeviceLog.Infrastructure.Identity.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeviceLog.Infrastructure.Configurations
{
    /// <summary>
    /// Configures the <see cref="AppUser"/> table schema, constraints, and relationships.
    /// </summary>
    public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.HasMany(u => u.UserRoles)
                .WithOne(ur => ur.UserApp)
                .HasForeignKey(ur => ur.UserId)
                .IsRequired();
        }
    }
}
