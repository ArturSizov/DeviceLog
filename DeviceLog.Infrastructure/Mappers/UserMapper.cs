using DeviceLog.Domain.Models;
using DeviceLog.Infrastructure.Identity.Supply;

namespace DeviceLog.Application.Mapping
{
    /// <summary>
    /// Provides high-performance, compile-time manual mapping extensions for user account data structures.
    /// Handles bidirectional data conversion between domain user models and infrastructure database entities.
    /// </summary>
    public static class UserMapper
    {
        /// <summary>
        /// Maps an application core layer domain <see cref="UserModel"/> instance into an infrastructure data layer <see cref="UserEntity"/>.
        /// Used primarily before creating, registering, or updating user records within the database storage.
        /// </summary>
        /// <param name="model">The core application domain user model container.</param>
        /// <returns>A newly instantiated and populated database-ready <see cref="UserEntity"/>.</returns>
        public static UserEntity ToEntity(this UserModel model) => new()
        {
            Id = model.Id,
            Name = model.Name,
            AppUserId = model.AppUserId,
            PollingIntervalSeconds = model.PollingIntervalSeconds,
            CreatedAt = model.CreatedAt
        };

        /// <summary>
        /// Maps an infrastructure data layer <see cref="UserEntity"/> retrieved from the database into a core layer domain <see cref="UserModel"/>.
        /// Used primarily when loading user profiles, credentials, or context identity into the application core.
        /// </summary>
        /// The tracking database entity instance fetched from the user repository.</param>
        /// <returns>An isolated, business-logic-ready <see cref="UserModel"/> container.</returns>
        public static UserModel ToModel(this UserEntity entity) => new()
        {
            Id = entity.Id,
            Name = entity.Name,
            AppUserId = entity.AppUserId,
            PollingIntervalSeconds = entity.PollingIntervalSeconds,
            DeviceCount = entity.Devices.Count,
            CreatedAt = entity.CreatedAt
        };
    }
}
