using DeviceLog.Infrastructure.Identity.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeviceLog.Infrastructure.Configurations
{
    /// <summary>
    /// App role configuration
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
