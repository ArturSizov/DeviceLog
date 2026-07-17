namespace DeviceLog.Application.Interfaces.Services
{
    /// <summary>
    /// Defines the security contract for managing user authentication context, 
    /// role-based checks, and resource access validation.
    /// </summary>
    public interface ISecurityService
    {
        /// <summary>
        /// Validates whether the currently authenticated user has legal access to a specific resource or user account.
        /// Primarily used to ensure users can only manage their own network devices.
        /// </summary>
        /// <param name="userId">The unique identifier (GUID) of the target user resource being accessed.</param>
        /// <param name="ct">A token to monitor for cancellation requests.</param>
        /// <returns>
        /// A tuple where <c>IsSuccess</c> is true if access is permitted; 
        /// otherwise, false, accompanied by an descriptive <c>Error</c> message.
        /// </returns>
        Task<(bool IsSuccess, string Error)> ValidateUserAccessAsync(Guid userId, CancellationToken ct = default);

        /// <summary>
        /// Synchronously checks if the currently authenticated user possesses Administrator privileges.
        /// </summary>
        /// <returns><see langword="true"/> if the current user is an admin; otherwise, <see langword="false"/>.</returns>
        Task<bool> IsAdminAsync(CancellationToken ct = default);

        /// <summary>
        /// Retrieves the unique identifier (GUID) of the currently authenticated user from the execution context.
        /// </summary>
        /// <param name="ct">A token to monitor for cancellation requests.</param>
        /// <returns>The user's GUID if authenticated; otherwise, <see langword="null"/>.</returns>
        Task<Guid> GetCurrentUserIdAsync(CancellationToken ct = default);

        /// <summary>
        /// Extracts the identity AppUserId from the current JWT token without a database round-trip.
        /// Used for operations that work directly with Identity (password change, role checks).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The identity user GUID from the JWT token.</returns>
        Task<Guid> GetCurrentAppUserIdAsync(CancellationToken ct = default);

        /// <summary>
        /// Synchronously retrieves the email address of the currently authenticated user from the execution context (claims).
        /// </summary>
        /// <returns>The user's email address string if authenticated; otherwise, <see langword="null"/>.</returns>
        string? GetCurrentUserEmail();
    }
}