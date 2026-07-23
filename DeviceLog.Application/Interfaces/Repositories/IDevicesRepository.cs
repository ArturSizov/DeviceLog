using DeviceLog.Contracts.DTO.Device;
using DeviceLog.Domain.Models;

namespace DeviceLog.Application.Interfaces.Repositories
{
    /// <summary>
    /// Defines the specialized data access contract for managing network devices.
    /// Optimized for CQRS architectures by replacing generic CRUD constraints with high-performance, primitive-based operations.
    /// </summary>
    public interface IDevicesRepository
    {
        /// <summary>
        /// Asynchronously retrieves a specific device domain model by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier (GUID) of the network device.</param>
        /// <param name="ct">A token to monitor for operation cancellation requests.</param>
        /// <returns>A task representing the operation. The task result contains the <see cref="DeviceModel"/> if located; otherwise, <see langword="null"/>.</returns>
        Task<DeviceModel?> GetByIdAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Retrieves all registered devices regardless of ownership.
        /// Intended for admin-level monitoring dashboards.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Collection of all devices in the system.</returns>
        Task<IEnumerable<DeviceModel>> GetAllAsync(CancellationToken ct = default);

        /// <summary>
        /// Retrieves all devices with their owner information eagerly loaded.
        /// Intended for admin-level views where device ownership must be displayed.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Collection of all devices with User navigation property populated.</returns>
        Task<IEnumerable<DeviceModel>> GetAllWithUsersAsync(CancellationToken ct = default);

        /// <summary>
        /// Asynchronously queries the persistence layer for a network device matching a specific IP address.
        /// </summary>
        /// <param name="ip">The network IP address string to search for.</param>
        /// <param name="ct">A token to monitor for operation cancellation requests.</param>
        /// <returns>A task representing the operation. The task result contains the matching <see cref="DeviceModel"/> if found; otherwise, <see langword="null"/>.</returns>
        Task<DeviceModel?> GetDeviceByIpAsync(string ip, CancellationToken ct = default);

        /// <summary>
        /// Asynchronously extracts a collection of all network devices allocated to a specific authorized user.
        /// </summary>
        /// <param name="userId">The unique identifier (GUID) of the user who owns the devices.</param>
        /// <param name="ct">A token to monitor for operation cancellation requests.</param>
        /// <returns>A task representing the operation. The task result contains an enumerable collection of <see cref="DeviceModel"/> instances.</returns>
        Task<IEnumerable<DeviceModel>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Retrieves all devices belonging to a user identified by their identity AppUserId.
        /// </summary>
        /// <param name="appUserId">The identity user GUID from ASP.NET Core Identity.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Collection of devices. Returns empty collection if user not found.</returns>
        Task<IEnumerable<DeviceModel>> GetByAppUserIdAsync(Guid appUserId, CancellationToken ct = default);

        /// <summary>
        /// Instantiates and schedules a new network device asset entity for record creation inside the database.
        /// Consumes flat primitive parameters to remain agnostic of how entity identifiers or structures are generated.
        /// </summary>
        /// <param name="name">The descriptive textual name for the new network device asset.</param>
        /// <param name="ip">The unique, valid network IP address string for the new device asset.</param>
        /// <param name="userId">The unique identifier (GUID) of the user record who owns this device registration.</param>
        /// /// <param name="isMonitoringEnabled">Sets a flag indicating whether the device is currently being monitored.</param>
        /// <param name="ct">A token to monitor for operation cancellation requests.</param>
        /// <returns>A task containing the newly generated unique tracking identifier (<see cref="Guid"/>) assigned to the created record.</returns>
        Task<Guid> CreateAsync(string name, string ip, Guid? userId, string? location, bool isMonitoringEnabled = true, CancellationToken ct = default);

        /// <summary>
        /// Directly schedules the permanent removal of a database record matching the provided tracking identifier.
        /// Optimized to run as a single-roundtrip database deletion without prior object extraction into server memory.
        /// </summary>
        /// <param name="id">The unique identifier (GUID) of the device to be deleted.</param>
        /// <param name="ct">A token to monitor for operation cancellation requests.</param>
        /// <returns>A task representing the asynchronous execution sequence.</returns>
        Task DeleteAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Directly triggers a fast partial database update targeting specific columns.
        /// Bypasses object change tracking and performs the action within a single database round-trip.
        /// </summary>
        /// <param name="id">The unique identifier (GUID) of the target device record being modified.</param>
        /// <param name="name">The updated descriptive textual name of the device asset.</param>
        /// <param name="ip">The updated valid network IP address string for the device asset.</param>
        /// <param name="userId">The unique identifier (GUID) of the user who owns this device registration.</param>
        /// <param name="location">The updated physical or logical location description. Can be <see langword="null"/>.</param>
        /// <param name="isMonitoringEnabled">Indicates whether the background ping monitoring is active for this device.</param>
        /// <param name="ct">A token to monitor for operation cancellation requests.</param>
        /// <returns>A task containing <see langword="true"/> if the device was successfully updated; otherwise, <see langword="false"/>.</returns>
        Task<bool> UpdateFieldsAsync(Guid id, string name, string ip, Guid? userId, string? location, bool isMonitoringEnabled, CancellationToken ct = default);

        /// <summary>
        /// Directly triggers a fast atomic update targeting only the online status column of a specific device.
        /// Bypasses object change tracking and executes as a single database round-trip.
        /// </summary>
        /// <param name="id">The unique identifier (GUID) of the target device record being modified.</param>
        /// <param name="isOnline">The new networking state value to apply. Set to <see langword="true"/> if reachable; otherwise, <see langword="false"/>.</param>
        /// <param name="ct">A token to monitor for operation cancellation requests.</param>
        /// <returns>A task containing <see langword="true"/> if the device status was successfully updated; otherwise, <see langword="false"/> (e.g., if the device was concurrently deleted).</returns>
        Task<bool> UpdateStatusAsync(Guid id, bool isOnline, CancellationToken ct = default);

        /// <summary>
        /// Retrieves all devices that have background monitoring enabled.
        /// Used exclusively by the polling service to determine which devices to ping.
        /// Returns lightweight read-only entities without change tracking for maximum performance.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Collection of devices where <see cref="DeviceModel.IsMonitoringEnabled"/> is true.</returns>
        Task<IEnumerable<DeviceModel>> GetMonitoredDevicesAsync(CancellationToken ct = default);

        /// <summary>
        /// Retrieves all devices with monitoring enabled along with their owner information.
        /// Eagerly loads the <see cref="DeviceModel.User"/> navigation property to access per-user polling intervals.
        /// Used exclusively by the background polling service to determine which devices to ping
        /// and at what frequency based on each user's <see cref="UserModel.PollingIntervalSeconds"/> setting.
        /// Returns read-only entities without change tracking for maximum performance.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Collection of monitored devices with their User property populated.</returns>
        Task<IEnumerable<DeviceModel>> GetMonitoredDevicesWithUserAsync(CancellationToken ct = default);

        /// <summary>
        /// Retrieves all users with their email and device count in a single query.
        /// /// <param name="ct">Cancellation token.</param>
        /// </summary>
        Task<IEnumerable<UserWithDevicesCountDto>> GetUsersWithDeviceCountAsync(CancellationToken ct = default);

        /// <summary>
        /// Retrieves a paginated list of all devices with their owner information eagerly loaded.
        /// Intended for admin dashboards where device ownership must be displayed.
        /// </summary>
        /// <param name="page">Page number, starting from 1.</param>
        /// <param name="pageSize">Number of devices per page. Recommended max: 100.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// A tuple containing:
        /// <list type="bullet">
        /// <item><description><c>Devices</c> — collection of device domain models with User navigation populated.</description></item>
        /// <item><description><c>TotalCount</c> — total number of devices in the system, used for pagination metadata.</description></item>
        /// </list>
        /// </returns>
        Task<(IEnumerable<DeviceModel> Devices, int TotalCount)> GetDevicesPaginatedAsync(int page, int pageSize, CancellationToken ct = default);
    }
}
