using DeviceLog.Contracts.Contracts.Response;

namespace DeviceLog.Application.Common.Interfaces
{
    /// <summary>
    /// Contract for identity and authentication operations.
    /// </summary>
    public interface IIdentityService
    {
        /// <summary>
        /// Authenticates user and generates JWT token.
        /// </summary>
        Task<BaseResponse<LoginResponse>> LoginAsync(string email, string password);

        /// <summary>
        /// Creates new identity user with role assignment.
        /// </summary>
        Task<BaseIdResponse> CreateAccountAsync(string email, string password, string name, string role = "User");

        /// <summary>
        /// Validates user credentials without issuing token.
        /// </summary>
        Task<BaseIdResponse> CheckPasswordAsync(string email, string password);

        /// <summary>
        /// Gets all roles assigned to a user.
        /// </summary>
        Task<BaseResponse<IList<string>>> GetUserRolesAsync(Guid userId);

        /// <summary>
        /// Hard-deletes user identity from the system.
        /// </summary>
        Task<BaseIdResponse> DeleteAccountAsync(Guid appUserId);

        /// <summary>
        /// Blocks user access with indefinite lockout.
        /// </summary>
        Task<BaseIdResponse> BlockAccountAsync(Guid appUserId);

        /// <summary>
        /// Restores access for blocked user.
        /// </summary>
        Task<BaseIdResponse> UnblockAccountAsync(Guid appUserId);

        /// <summary>
        /// Changes password after verifying current one.
        /// </summary>
        Task<BaseIdResponse> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword);

        /// <summary>
        /// Checks if email is already registered.
        /// </summary>
        Task<BaseIdResponse> EmailExistsAsync(string email);

        /// <summary>
        /// Finds user GUID by email.
        /// </summary>
        Task<BaseIdResponse> FindIdByEmailAsync(string email);

        /// <summary>
        /// Gets user email by identity ID.
        /// </summary>
        Task<BaseResponse<string>> GetEmailByAppUserIdAsync(Guid appUserId);

        /// <summary>
        /// Generates a password reset token for the specified user. Admin only.
        /// </summary>
        Task<BaseResponse<string>> GeneratePasswordResetTokenAsync(Guid appUserId);

        /// <summary>
        /// Generates a password reset token by email. No authentication required.
        /// </summary>
        Task<BaseIdResponse> GeneratePasswordResetTokenByEmailAsync(string email);

        /// <summary>
        /// Resets password using email, token, and new password. No authentication required.
        /// </summary>
        Task<BaseIdResponse> ResetPasswordByEmailAsync(string email, string token, string newPassword);
    }
}