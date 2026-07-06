using DeviceLog.Infrastructure.Identity.Supply;
using DeviceLog.Infrastructure.Identity.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Reflection;

namespace DeviceLog.Infrastructure
{
    /// <summary>
    /// Database context for the application, integrating custom Identity entities with UUID/Guid identifiers.
    /// </summary>
    public class DeviceLogDbContext : IdentityDbContext<AppUser, AppRole, Guid, IdentityUserClaim<Guid>, AppUserRole, IdentityUserLogin<Guid>, IdentityRoleClaim<Guid>, IdentityUserToken<Guid>>
    {
        /// <summary>
        /// Gets or sets the database table for application business users.
        /// </summary>
        public DbSet<UserEntity> UsersEntity { get; set; }

        /// <summary>
        /// Gets or sets the database table for tracked equipment and devices.
        /// </summary>
        public DbSet<DeviceEntity> DevicesEntity { get; set; }

        public DeviceLogDbContext(DbContextOptions<DeviceLogDbContext> options, IConfiguration configuration) : base(options)
        {
        }

        /// <summary>
        /// Configures the database schema mappings, identity constraints, and global field conventions.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var decimalProps = modelBuilder.Model
                            .GetEntityTypes()
                            .SelectMany(t => t.GetProperties())
                            .Where(p => (Nullable.GetUnderlyingType(p.ClrType) ?? p.ClrType) == typeof(decimal));

            foreach (var property in decimalProps)
            {
                property.SetPrecision(18);
                property.SetScale(2);
            }

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
