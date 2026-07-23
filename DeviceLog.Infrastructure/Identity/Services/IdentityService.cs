using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Errors;
using DeviceLog.Infrastructure.Identity.Supply;
using DeviceLog.Infrastructure.Identity.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DeviceLog.Infrastructure.Identity.Services
{
    /// <summary>
    /// Implements identity and authentication operations using ASP.NET Core Identity.
    /// </summary>
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly ITokenService _tokenService;

        /// <summary>
        /// Initializes the identity service with required ASP.NET Core Identity dependencies.
        /// </summary>
        /// <param name="userManager">User manager for identity operations.</param>
        /// <param name="roleManager">Role manager for role validation and assignment.</param>
        /// <param name="tokenService">Token generator for JWT creation.</param>
        public IdentityService(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, ITokenService tokenService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _tokenService = tokenService;
        }

        /// <inheritdoc/>
        public async Task<BaseResponse<LoginResponse>> LoginAsync(string email, string password, CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null || !await _userManager.CheckPasswordAsync(user, password))
                return BaseResponse<LoginResponse>.ValidationError("Credentials", ErrorCodes.InvalidCredentials, "Invalid email or password");

            if (user.UserEntity?.IsDeleted == true)
                return BaseResponse<LoginResponse>.ValidationError("Account", ErrorCodes.AccountDeactivated, "Account is deactivated");

            var roles = await _userManager.GetRolesAsync(user);

            var (token, expiration) = _tokenService.GenerateJwtToken(
                user.Id.ToString(),
                user.UserName ?? email,
                roles);

            return BaseResponse<LoginResponse>.Success(new LoginResponse
            {
                Token = token,
                UserId = user.Id,
                Roles = roles,
                Expiration = expiration
            });
        }

        /// <inheritdoc/>
        public async Task<BaseIdResponse> CreateAccountAsync(string email, string password, string name, string role = "User", CancellationToken ct = default)
        {
            if (!await _roleManager.RoleExistsAsync(role))
                return BaseIdResponse.ValidationError("Role", ErrorCodes.RoleNotFound, $"Role '{role}' does not exist");

            if (await _userManager.FindByEmailAsync(email) != null)
                return BaseIdResponse.ValidationError("Email", ErrorCodes.EmailAlreadyExists, "Email already registered");

            var appUser = new AppUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                UserEntity = new UserEntity
                {
                    Id = Guid.NewGuid(),
                    Name = name,
                    IsDeleted = false
                }
            };

            var result = await _userManager.CreateAsync(appUser, password);

            if (!result.Succeeded)
                return BaseIdResponse.Failure(result.Errors.Select(e => e.Description));

            var roleResult = await _userManager.AddToRoleAsync(appUser, role);

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(appUser);
                return BaseIdResponse.Failure(roleResult.Errors.Select(e => e.Description));
            }

            return BaseIdResponse.Success(appUser.Id);
        }

        /// <inheritdoc/>
        public async Task<BaseIdResponse> CheckPasswordAsync(string email, string password, CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                return BaseIdResponse.ValidationError("Email", ErrorCodes.UserNotFound, "User not found");

            var isValid = await _userManager.CheckPasswordAsync(user, password);

            return isValid
                ? BaseIdResponse.Success(user.Id)
                : BaseIdResponse.ValidationError("Password", ErrorCodes.InvalidCredentials, "Invalid password");
        }

        /// <inheritdoc/>
        public async Task<BaseResponse<IList<string>>> GetUserRolesAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user == null)
                return BaseResponse<IList<string>>.ValidationError("UserId", ErrorCodes.UserNotFound, "User not found");

            var roles = await _userManager.GetRolesAsync(user);
            return BaseResponse<IList<string>>.Success(roles);
        }

        /// <inheritdoc/>
        public async Task<BaseIdResponse> DeleteAccountAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _userManager.Users
                 .Include(u => u.UserEntity)
                 .ThenInclude(u => u!.Devices)
                 .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return BaseIdResponse.ValidationError("UserId", ErrorCodes.UserNotFound, "User not found");

            if (user.UserEntity?.Devices.Any() == true)
                return BaseIdResponse.ValidationError(
                    "Devices", ErrorCodes.ValidationFailed,
                    $"Cannot delete user. {user.UserEntity.Devices.Count} device(s) still assigned.");

            var result = await _userManager.DeleteAsync(user);

            return result.Succeeded
                ? BaseIdResponse.Success(userId)
                : BaseIdResponse.ValidationError("UserId", ErrorCodes.ValidationFailed,
                    result.Errors.First().Description);
        }

        /// <inheritdoc/>
        public async Task<BaseIdResponse> BlockAccountAsync(Guid appUserId, CancellationToken ct = default)
        {
            var user = await _userManager.Users
                .Include(u => u.UserEntity)
                .FirstOrDefaultAsync(u => u.Id == appUserId);

            if (user == null)
                return BaseIdResponse.ValidationError("AppUserId", ErrorCodes.UserNotFound, "User not found");

            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);

            user.UserEntity?.IsDeleted = true;

            var result = await _userManager.UpdateAsync(user);

            return result.Succeeded
               ? BaseIdResponse.Success(appUserId)
               : BaseIdResponse.ValidationError("AppUserId", ErrorCodes.ValidationFailed,
                   result.Errors.First().Description);
        }

        /// <inheritdoc/>
        public async Task<BaseIdResponse> UnblockAccountAsync(Guid appUserId, CancellationToken ct = default)
        {
            var user = await _userManager.Users
                .Include(u => u.UserEntity)
                .FirstOrDefaultAsync(u => u.Id == appUserId);

            if (user == null)
                return BaseIdResponse.ValidationError("UserId", ErrorCodes.UserNotFound, "User not found");

            await _userManager.SetLockoutEndDateAsync(user, null);

            user.UserEntity?.IsDeleted = false;

            var result = await _userManager.UpdateAsync(user);

            return result.Succeeded
               ? BaseIdResponse.Success(appUserId)
               : BaseIdResponse.ValidationError("AppUserId", ErrorCodes.ValidationFailed,
                   result.Errors.First().Description);
        }

        /// <inheritdoc/>
        public async Task<BaseIdResponse> ChangePasswordAsync(Guid appUSerId, string currentPassword, string newPassword, CancellationToken ct = default)
        {
            var user = await _userManager.FindByIdAsync(appUSerId.ToString());

            if (user == null)
                return BaseIdResponse.ValidationError("AppUserId", ErrorCodes.UserNotFound, "User not found");

            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);

            return result.Succeeded
               ? BaseIdResponse.Success(appUSerId)
               : BaseIdResponse.ValidationError("AppUserId", ErrorCodes.ValidationFailed,
                   result.Errors.First().Description);
        }

        /// <inheritdoc/>
        public async Task<BaseIdResponse> EmailExistsAsync(string email, CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);

            return user != null
                ? BaseIdResponse.Success(user.Id)
                : BaseIdResponse.ValidationError("Email", ErrorCodes.UserNotFound, "User with this email not found");
        }

        /// <inheritdoc/>
        public async Task<BaseIdResponse> FindIdByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);

            return user != null
                ? BaseIdResponse.Success(user.Id)
                : BaseIdResponse.ValidationError("Email", ErrorCodes.UserNotFound, "User with this email not found");
        }

        /// <inheritdoc/>
        public async Task<BaseResponse<string>> GetEmailByAppUserIdAsync(Guid appUserId, CancellationToken ct = default)
        {
            var user = await _userManager.FindByIdAsync(appUserId.ToString());

            return user != null
                ? BaseResponse<string>.Success(user.Email!)
                : BaseResponse<string>.ValidationError("UserId", ErrorCodes.UserNotFound, "User not found");
        }

        /// <inheritdoc/>
        public async Task<Dictionary<Guid, string>> GetEmailsByAppUserIdsBatchAsync(IEnumerable<Guid> appUserIds, CancellationToken ct = default)
        {
            var ids = appUserIds.Select(id => id.ToString()).ToList();

            var users = await _userManager.Users
                .Where(u => ids.Contains(u.Id.ToString()))
                .Select(u => new { u.Id, u.Email })
                .ToListAsync();

            return users.ToDictionary(u => Guid.Parse(u.Id.ToString()), u => u.Email ?? string.Empty);
        }

        /// <inheritdoc/>
        public async Task<BaseResponse<string>> GeneratePasswordResetTokenAsync(Guid appUserId, CancellationToken ct = default)
        {
            var user = await _userManager.FindByIdAsync(appUserId.ToString());

            if (user == null)
                return BaseResponse<string>.ValidationError("UserId", ErrorCodes.UserNotFound, "User not found");

            if (await _userManager.IsLockedOutAsync(user))
                return BaseResponse<string>.ValidationError("Email", ErrorCodes.AccountDeactivated,
                    "Account is temporarily locked. Try again later.");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            return BaseResponse<string>.Success(token);
        }

        /// <inheritdoc/>
        public async Task<BaseIdResponse> ResetPasswordAsync(Guid appUserId, string token, string newPassword, CancellationToken ct = default)
        {
            var user = await _userManager.FindByIdAsync(appUserId.ToString());

            if (user == null)
                return BaseIdResponse.ValidationError("UserId", ErrorCodes.UserNotFound, "User not found");

            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (!result.Succeeded)
            {
                await _userManager.AccessFailedAsync(user);

                return BaseIdResponse.ValidationError("Token", ErrorCodes.ValidationFailed,
                    "Invalid or expired reset token");
            }

            await _userManager.ResetAccessFailedCountAsync(user);

            return result.Succeeded
                ? BaseIdResponse.Success(appUserId)
                : BaseIdResponse.ValidationError("Password", ErrorCodes.ValidationFailed, result.Errors.First().Description);
        }

        /// <inheritdoc/>
        public async Task<BaseIdResponse> GeneratePasswordResetTokenByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return BaseIdResponse.ValidationError("Email", ErrorCodes.UserNotFound, "User not found");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            //TODO: Sending via email (once IEmailService is available)

            return BaseIdResponse.Success(user.Id);
        }

        /// <inheritdoc/>
        public async Task<BaseIdResponse> ResetPasswordByEmailAsync(string email, string token, string newPassword, CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return BaseIdResponse.ValidationError("Email", ErrorCodes.UserNotFound, "User not found");

            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

            return result.Succeeded
                ? BaseIdResponse.Success(user.Id)
                : BaseIdResponse.ValidationError("Password", ErrorCodes.ValidationFailed, result.Errors.First().Description);
        }
    }
}