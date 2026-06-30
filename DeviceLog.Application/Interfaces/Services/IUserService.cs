using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.DTO.User;

namespace DeviceLog.Application.Interfaces.Services
{
    /// <summary>
    /// Defines the business logic contract for managing user accounts, registration, and profile operations.
    /// Acts as an intermediary between the API controllers and the data access layer.
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Registers a new user in the system with a specified role.
        /// Handles password hashing, uniqueness validation, and initial role assignment.
        /// </summary>
        /// <param name="dto">The registration data transfer object containing user credentials.</param>
        /// <param name="role">The security role to assign to the user. Defaults to "user".</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A standardized response containing the unique identifier of the newly created user.</returns>
        Task<BaseIdResponse> RegisterUserAsync(RegisterUserDto dto, string role = "user", CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves a list of all registered users in the system.
        /// Typically restricted to administrators.
        /// </summary>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A standardized response containing a collection of user profiles.</returns>
        Task<BaseResponse<IEnumerable<UserDto>>> ReadAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves the profile details of a specific user by their unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier (GUID) of the user.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A standardized response containing the requested user profile data if found.</returns>
        Task<BaseResponse<UserDto>> ReadAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates the profile information of an existing user.
        /// </summary>
        /// <param name="user">The data transfer object containing updated user details.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A standardized response containing the updated user profile.</returns>
        Task<BaseResponse<UserDto>> UpdateAsync(UserDto user, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes a user account from the system by their unique identifier.
        /// May handle cascading deletion or archiving of associated network devices.
        /// </summary>
        /// <param name="id">The unique identifier (GUID) of the user to be deleted.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A standardized response confirming the deletion along with the identifier of the removed user.</returns>
        Task<BaseIdResponse> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
