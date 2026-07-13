// Infrastructure/Identity/Seed/IdentitySeed.cs
using DeviceLog.Domain.Models;
using DeviceLog.Infrastructure.Identity.Supply;
using DeviceLog.Infrastructure.Identity.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DeviceLog.Infrastructure.Identity.Seed
{
    /// <summary>
    /// Seeds default roles and admin user on first application startup.
    /// </summary>
    public static class IdentitySeed
    {
        /// <summary>
        /// Admin account credentials for initial setup.
        /// Must be changed in production via configuration.
        /// </summary>
        private const string AdminEmail = "admin@mail.ru";
        private const string AdminPassword = "123654789!";
        private const string AdminName = "Administrator";

        /// <summary>
        /// Default roles created on first run.
        /// </summary>
        private static readonly string[] DefaultRoles = ["Admin", "User"];

        /// <summary>
        /// Ensures default roles and admin user exist in the database.
        /// Safe to call multiple times — skips if already seeded.
        /// </summary>
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
                .CreateLogger("IdentitySeed");

            await SeedRolesAsync(roleManager, logger);
            await SeedAdminUserAsync(userManager, logger);
        }

        private static async Task SeedRolesAsync(RoleManager<AppRole> roleManager, ILogger logger)
        {
            foreach (var roleName in DefaultRoles)
            {
                if (await roleManager.RoleExistsAsync(roleName))
                    continue;

                var role = new AppRole
                {
                    Id = Guid.NewGuid(),
                    Name = roleName,
                    NormalizedName = roleName.ToUpperInvariant()
                };

                var result = await roleManager.CreateAsync(role);

                if (result.Succeeded)
                    logger.LogInformation("Seed: Role '{Role}' created", roleName);
                else
                    logger.LogError("Seed: Failed to create role '{Role}': {Errors}",
                        roleName, string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        private static async Task SeedAdminUserAsync(UserManager<AppUser> userManager, ILogger logger)
        {
            var existingAdmin = await userManager.FindByEmailAsync(AdminEmail);
            if (existingAdmin != null)
                return;

            var admin = new AppUser
            {
                Id = Guid.NewGuid(),
                UserName = AdminEmail,
                Email = AdminEmail,
                EmailConfirmed = true,
                UserEntity = new UserEntity
                {
                    Id = Guid.NewGuid(),
                    Name = AdminName,
                    IsDeleted = false
                }
            };

            var result = await userManager.CreateAsync(admin, AdminPassword);

            if (!result.Succeeded)
            {
                logger.LogError("Seed: Failed to create admin user: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
                return;
            }

            await userManager.AddToRoleAsync(admin, "Admin");
            logger.LogInformation("Seed: Admin user '{Email}' created", AdminEmail);
        }
    }
}