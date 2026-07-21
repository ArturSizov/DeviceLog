using DeviceLog.Application.Features.Commands.AppUser;
using DeviceLog.Application.Features.Commands.User;
using DeviceLog.Application.Features.Queries.User;
using DeviceLog.Application.Interfaces.Services;
using DeviceLog.Contracts.Contracts.Request.User;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.AppUser;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeviceLog.Api.Controllers
{
    /// <summary>
    /// Current authenticated user profile management.
    /// Allows users to view their profile, change password, and delete their own account.
    /// </summary>
    [Route("api/user")]
    [Authorize]
    public class UserController : BaseApiController
    {
        private readonly IMediator _mediator;
        private readonly ISecurityService _securityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserController"/> class.
        /// </summary>
        /// <param name="logger">Structured logger for user action tracing.</param>
        /// <param name="mediator">CQRS mediator for command and query dispatch.</param>
        /// <param name="securityService">Service for extracting current user identity from JWT claims.</param>
        public UserController(IMediator mediator, ISecurityService securityService)
        {
            _mediator = mediator;
            _securityService = securityService;
        }

        /// <summary>
        /// Returns the profile of the currently authenticated user.
        /// <param name="ct">A token to monitor for cancellation requests.</param>
        /// Includes display name, email, device count, and account creation date.
        /// </summary>
        /// <returns>User profile data.</returns>
        /// <response code="200">Profile retrieved successfully.</response>
        /// <response code="401">User is not authenticated or token has expired.</response>
        /// <response code="404">Profile not found for the authenticated user.</response>
        [HttpGet("profile")]
        [ProducesResponseType(typeof(BaseResponse<UserProfileResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetProfile(CancellationToken ct)
        {
            var userId = await _securityService.GetCurrentUserIdAsync(ct);
            var result = await _mediator.Send(new GetUserProfileQuery(userId), ct);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Changes the current user's password after verifying the existing one.
        /// </summary>
        /// <param name="request">Password change request with current and new passwords.</param>
        /// <param name="ct">A token to monitor for cancellation requests.</param>
        /// <returns>Confirmation of successful password change.</returns>
        /// <response code="200">Password changed successfully.</response>
        /// <response code="400">Current password is incorrect or new password fails validation.</response>
        /// <response code="401">User is not authenticated or token has expired.</response>
        [HttpPost("change-password")]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ChangeMyPassword([FromBody] ChangePasswordRequest request, CancellationToken ct)
        {
            var appUserId = await _securityService.GetCurrentAppUserIdAsync(ct);
            var command = new ChangePasswordCommand(appUserId, request.CurrentPassword, request.NewPassword);
            var result = await _mediator.Send(command, ct);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Permanently deletes the currently authenticated user's account.
        /// <param name="ct">A token to monitor for cancellation requests.</param>
        /// This action is irreversible.
        /// </summary>
        /// <returns>Deleted user identifier on success.</returns>
        /// <response code="200">Account permanently deleted.</response>
        /// <response code="400">Deletion failed due to business rule violation.</response>
        /// <response code="401">User is not authenticated or token has expired.</response>
        [HttpDelete("account")]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> DeleteAccount(CancellationToken ct)
        {
            var userId = await _securityService.GetCurrentUserIdAsync(ct);
            var result = await _mediator.Send(new DeleteUserCommand(userId), ct);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Updates the current authenticated user's profile name.
        /// </summary>
        /// <param name="request">Updated profile data.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>User ID on success.</returns>
        /// <response code="200">Profile updated successfully.</response>
        /// <response code="400">Validation error.</response>
        /// <response code="401">User is not authenticated.</response>
        [HttpPut("profile")]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult>Update([FromBody] UpdateMyProfileRequest request, CancellationToken ct)
        {
            var userId = await _securityService.GetCurrentUserIdAsync(ct);
            var command = new UpdateMyProfileCommand(userId, request.Name);
            var result = await _mediator.Send(command, ct);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Updates the polling interval for the current monitored my devices.
        /// All devices belonging to the user will be pinged at this frequency.
        /// </summary>
        /// <param name="intervalSeconds">Polling interval in seconds (minimum 10).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>User ID on success.</returns>
        /// <response code="200">Polling interval updated successfully.</response>
        /// <response code="400">Invalid interval value.</response>
        /// <response code="401">User is not authenticated.</response>
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [HttpPut("polling-interval")]
        public async Task<IActionResult> UpdatePollingInterval([FromBody] int intervalSeconds, CancellationToken ct)
        {
            var userId = await _securityService.GetCurrentUserIdAsync(ct);
            var command = new UpdateUserPollingIntervalCommand(userId, intervalSeconds);
            var result = await _mediator.Send(command, ct);
            return ProcessResponse(result);
        }
    }
}
