using DeviceLog.Infrastructure.Identity.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeviceLog.Infrastructure.Configurations
{
    /// <summary>
    /// Configures the <see cref="AppRole"/> table schema, constraints, and relationships.
    /// </summary>
    public class AppRoleConfiguration : IEntityTypeConfiguration<AppRole>
    {
        public void Configure(EntityTypeBuilder<AppRole> builder)
        {
            builder.HasMany(r => r.UserRoles)
                .WithOne(ur => ur.RoleApp)
                .HasForeignKey(ur => ur.RoleId)
                .IsRequired();
        }
    }
}
