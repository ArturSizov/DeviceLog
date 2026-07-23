using DeviceLog.Contracts.DTO.Device;
using DeviceLog.Domain.Models;

namespace DeviceLog.Application.Interfaces.Repositories
{
    /// <summary>
    /// Defines the repository contract specifically for managing user accounts (<see cref="UserModel"/>).
    /// Inherits basic CRUD operations with a <see cref="Guid"/> as the primary identifier.
    /// </summary>
    public interface IUsersRepository
    {
        /// <summary>
        /// Asynchronously creates a new user profile entity in the persistent storage using flat primitive properties.
        /// </summary>
        /// <param name="name">The name or username of the new user asset.</param>
        /// <param name="appUserId">The unique identifier linking this profile to the core identity system.</param>
        /// <param name="cancellationToken">A token to monitor for operation cancellation requests.</param>
        /// <returns>A task containing the newly generated unique tracking identifier (<see cref="Guid"/>) assigned to the user.</returns>
        Task<Guid> CreateAsync(string name, Guid appUserId, CancellationToken cancellationToken = default);


        /// <summary>
        /// Directly schedules the permanent removal of a user profile database record matching the provided tracking identifier.
        /// Optimized to run as a single-roundtrip database deletion without prior object extraction into server memory.
        /// </summary>
        /// <param name="id">The unique identifier (GUID) of the user profile record to be deleted.</param>
        /// <param name="ct">A token to monitor for operation cancellation requests.</param>
        /// <returns>A task representing the asynchronous execution sequence.</returns>
        Task DeleteAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Asynchronously retrieves a specific user domain profile model by its unique internal identifier.
        /// </summary>
        /// <param name="id">The unique identifier (GUID) of the user record.</param>
        /// <param name="ct">A token to monitor for operation cancellation requests.</param>
        /// <returns>A task representing the operation. The task result contains the <see cref="UserModel"/> if located; otherwise, <see langword="null"/>.</returns>
        Task<UserModel?> GetByIdAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Asynchronously retrieves a user domain profile model by cross-referencing its core identity authentication system identifier.
        /// Essential for resolving the active business profile using claims derived from JWT tokens or HTTP context security sessions.
        /// </summary>
        /// <param name="appUserId">The unique identifier (GUID) originating from the authentication infrastructure system.</param>
        /// <param name="ct">A token to monitor for operation cancellation requests.</param>
        /// <returns>
        /// A task representing the asynchronous read operation. 
        /// The task result contains the populated <see cref="UserModel"/> if found; otherwise, <see langword="null"/>.
        /// </returns>
        Task<UserModel?> GetByAppUserIdAsync(Guid appUserId, CancellationToken ct = default);

        /// <summary>
        /// Directly triggers a fast partial database update targeting user profile columns via flat primitive parameters.
        /// Bypasses object change tracking loops and executes within a single remote database round-trip.
        /// </summary>
        /// <param name="id">The unique identifier (GUID) of the target user record being modified.</param>
        /// <param name="name">The updated descriptive textual name or username for the profile asset.</param>
        /// <param name="appUserId">The updated unique identifier linking this profile to the core identity system.</param>
        /// <param name="isDeleted">Indicates whether the user account is soft-deleted (archived) from active directories.</param>
        /// <param name="ct">A token to monitor for operation cancellation requests.</param>
        /// <returns>
        /// A task containing <see langword="true"/> if exactly one user record was located and modified; 
        /// otherwise, <see langword="false"/> (e.g., if the user was concurrently removed from system persistence).
        /// </returns>
        Task<bool> UpdateFieldsAsync(Guid id, string name, Guid appUserId, bool isDeleted, CancellationToken ct = default);

        /// <summary>
        /// Asynchronously flags a user profile as soft-deleted (archived) in the database without permanent physical removal.
        /// Executes directly within a single remote database round-trip, bypassing object change tracking loops.
        /// </summary>
        /// <param name="id">The unique identifier (GUID) of the user profile record to be archived.</param>
        /// <param name="ct">A token to monitor for operation cancellation requests.</param>
        /// <returns>
        /// A task containing <see langword="true"/> if exactly one user record was located and flagged; 
        /// otherwise, <see langword="false"/> (e.g., if the user record does not exist or was already physically deleted).
        /// </returns>
        Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Asynchronously scans the persistent storage to compile a complete list of all registered user profiles.
        /// Leverages tracking suspension optimizations for read-only pipeline execution efficiency.
        /// </summary>
        /// <param name="cancellationToken">A token to monitor for operation cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation. The task result contains an enumerable collection of pure domain <see cref="UserModel"/> instances.</returns>
        Task<IEnumerable<UserModel>> ReadAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Asynchronously checks whether a user entity exists in the persistent store matching the specified identifier.
        /// </summary>
        /// <param name="userId">The unique identifier of the user to locate.</param>
        /// <param name="ct">A token to monitor for execution cancellation requests.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. 
        /// The task result contains <see langword="true"/> if the user exists; otherwise, <see langword="false"/>.
        /// </returns>
        Task<bool> ExistsUserAsync(Guid? userId, CancellationToken ct = default);

        /// <summary>
        /// Asynchronously checks whether a app user entity exists in the persistent store matching the specified identifier.
        /// </summary>
        /// <param name="appUserId">The unique identifier of the app user to locate.</param>
        /// <param name="ct">A token to monitor for execution cancellation requests.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. 
        /// The task result contains <see langword="true"/> if the user exists; otherwise, <see langword="false"/>.
        /// </returns>
        Task<bool> ExistsAppUserAsync(Guid appUserId, CancellationToken ct = default);

        /// <summary>
        /// Updates the current authenticated user's own profile name.
        /// Does not allow changing AppUserId or IsDeleted flag.
        /// </summary>
        /// <param name="id">User unique identifier.</param>
        /// <param name="name">New profile name.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if the user was found and updated; otherwise, false.</returns>
        Task<bool> UpdateOwnProfileAsync(Guid id, string name, CancellationToken ct = default);

        /// <summary>
        /// Updates the polling interval for a specific user.
        /// Executes a direct database update without loading the entity into memory.
        /// </summary>
        /// <param name="id">Domain user GUID.</param>
        /// <param name="intervalSeconds">New polling interval in seconds.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if the user was found and updated; otherwise false.</returns>
        Task<bool> UpdateFieldPollingIntervalAsync(Guid id, int intervalSeconds, CancellationToken ct = default);

        /// <summary>
        /// Retrieves a paginated list of users with their device counts.
        /// Executes as a single database round-trip with COUNT and paging in one query.
        /// </summary>
        /// <param name="page">Page number, starting from 1.</param>
        /// <param name="pageSize">Number of users per page. Recommended max: 100.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// A tuple containing:
        /// <list type="bullet">
        /// <item><description><c>Users</c> — collection of user projections with Id, Name, AppUserId, IsDeleted, and DeviceCount.</description></item>
        /// <item><description><c>TotalCount</c> — total number of users matching the query, used for pagination metadata.</description></item>
        /// </list>
        /// </returns>
        Task<(IEnumerable<UserWithDevicesCountDto> Users, int TotalCount)> GetUsersPaginatedAsync(int page, int pageSize, CancellationToken ct = default);
    }
}
