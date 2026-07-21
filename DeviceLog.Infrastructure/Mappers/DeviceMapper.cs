using DeviceLog.Domain.Models;
using DeviceLog.Infrastructure.Identity.Supply;

namespace DeviceLog.Application.Mapping
{
    /// <summary>
    /// Provides high-performance, compile-time manual mapping extensions for device data structures.
    /// Handles bidirectional data conversion between domain models and infrastructure database entities.
    /// </summary>
    public static class DeviceMapper
    {
        /// <summary>
        /// Maps an application core layer domain <see cref="DeviceModel"/> instance into an infrastructure data layer <see cref="DeviceEntity"/>.
        /// Used primarily before persisting device data updates or new records to the database storage.
        /// </summary>
        /// <param name="model">The core application domain device model container.</param>
        /// <returns>A newly instantiated and populated database-ready <see cref="DeviceEntity"/>.</returns>
        public static DeviceEntity ToEntity(this DeviceModel model) => new()
        {
            Id = model.Id,
            Name = model.Name,
            UserId = model.UserId,
            Ip = model.Ip,
            IsOnline = model.IsOnline,
            IsMonitoringEnabled = model.IsMonitoringEnabled,
            Location = model.Location,
            LastSeen = model.LastSeen,
            User = model.User?.ToEntity()!
        };

        /// <summary>
        /// Maps an infrastructure data layer <see cref="DeviceEntity"/> retrieved from the database into a core layer domain <see cref="DeviceModel"/>.
        /// Used primarily when passing loaded database records up into the business logic execution context.
        /// </summary>
        /// The tracking database entity instance fetched from the repository.</param>
        /// <returns>An isolated, business-logic-ready <see cref="DeviceModel"/> container.</returns>
        public static DeviceModel ToModel(this DeviceEntity entity) => new()
        {
            Id = entity.Id,
            Ip = entity.Ip,
            UserId = entity.UserId,
            Location = entity.Location,
            IsOnline = entity.IsOnline,
            IsMonitoringEnabled = entity.IsMonitoringEnabled,
            Name = entity.Name,
            User = entity.User?.ToModel(),
            LastSeen = entity.LastSeen
        };
    }
}
