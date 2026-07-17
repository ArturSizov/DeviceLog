using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace DeviceLog.Infrastructure.Services
{
    public class SecurityService : ISecurityService
    {
        /// <summary>
        /// Unit of work
        /// </summary>
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Logger
        /// </summary>
        private readonly ILogger<SecurityService> _logger;

        /// <summary>
        /// Http context accessor
        /// </summary>
        private readonly IHttpContextAccessor _httpContextAccessor;

        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="unitOfWork"></param>
        /// <param name="logger"></param>
        /// <param name="httpContextAccessor"></param>
        public SecurityService(IUnitOfWork unitOfWork, ILogger<SecurityService> logger, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <inheritdoc/>
        public string? GetCurrentUserEmail()
        {
            var currentUser = _httpContextAccessor.HttpContext?.User;

            return currentUser?.FindFirst(ClaimTypes.Email)?.Value
                ?? currentUser?.FindFirst("email")?.Value;
        }

        /// <inheritdoc/>
        public async Task<Guid> GetCurrentUserIdAsync(CancellationToken ct = default)
        {
            var nameIdentifierClaim = _httpContextAccessor.HttpContext?.User
                ?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!Guid.TryParse(nameIdentifierClaim, out var appUserId))
                throw new UnauthorizedAccessException("User is not authenticated");

            var userProfile = await _unitOfWork.UsersRepository
                .GetByAppUserIdAsync(appUserId, ct);

            return userProfile is null
                ? throw new InvalidOperationException($"User profile not found for identity {appUserId}")
                : userProfile.Id;
        }

        /// <inheritdoc/>
        public async Task<Guid> GetCurrentAppUserIdAsync(CancellationToken ct = default)
        {
            var claimValue = _httpContextAccessor.HttpContext?.User
                ?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!Guid.TryParse(claimValue, out var appUserId))
                throw new UnauthorizedAccessException("User is not authenticated");

            return appUserId;
        }

        /// <inheritdoc/>
        public Task<bool> IsAdminAsync(CancellationToken ct = default)
        {
            var isAdmin = _httpContextAccessor.HttpContext?.User
                .IsInRole("Admin") ?? false;

            return Task.FromResult(isAdmin);
        }

        /// <inheritdoc/>
        public async Task<(bool IsSuccess, string Error)> ValidateUserAccessAsync(Guid userId, CancellationToken ct = default)
        {
            var currentUser = _httpContextAccessor.HttpContext?.User;

            if (currentUser != null && (currentUser.IsInRole("admin") || currentUser.IsInRole("Admin")))
                return (true, string.Empty);

            var nameIdentifierClaim = currentUser?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!Guid.TryParse(nameIdentifierClaim, out var authenticatedUserId))
            {
                _logger.LogError("Security system breakdown: Unable to resolve a valid Guid from user NameIdentifier claim context.");
                return (false, "Access denied. Invalid user identity.");
            }

            var userProfile = await _unitOfWork.UsersRepository.GetByIdAsync(userId, ct);

            if (userProfile == null)
            {
                _logger.LogWarning("Access evaluation suspended. User record {Id} not found.", userId);
                return (false, "Resource not found.");
            }

            if (authenticatedUserId != userProfile.AppUserId)
            {
                _logger.LogCritical("Security breach attempt blocked! User {AuthId} tried to access data owned by User {UserId}.",
                    authenticatedUserId, userId);

                return (false, "Resource not found.");
            }

            return (true, string.Empty);
        }
    }
}
