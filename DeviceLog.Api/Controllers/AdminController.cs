using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Features.Commands.AppUser;
using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Features.Queries.AppUser;
using DeviceLog.Application.Features.Queries.Device;
using DeviceLog.Application.Features.Queries.User;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Request.AppUser;
using DeviceLog.Contracts.Contracts.Request.Device;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.AppUser;
using DeviceLog.Contracts.Contracts.Response.Device;
using DeviceLog.Contracts.Errors;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeviceLog.Api.Controllers
{
    /// <summary>
    /// Administrative user management endpoints.
    /// All operations require Admin role authorization.
    /// Provides user lifecycle control: deletion, blocking, unblocking, and role inspection.
    /// </summary>
    [Route("api/admin")] 
    [Authorize(Roles = "Admin")]
    public class AdminController : BaseApiController
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IIdentityService _identityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdminController"/> class.
        /// </summary>
        /// <param name="logger">Structured logger for administrative action tracing.</param>
        /// <param name="mediator">CQRS mediator for command and query dispatch.</param>
        public AdminController(IMediator mediator, IUnitOfWork unitOfWork, IIdentityService identityService)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
            _identityService = identityService;
        }

        /// <summary>
        /// Creates a new user account with specified role.
        /// Allows admins to create other admins or regular users.
        /// </summary>
        /// <param name="request">Create user request with email, password, name, and role.</param>
        /// <param name="ct">A token to monitor for cancellation requests.</param>
        /// <returns>New user ID on success.</returns>
        /// <response code="200">User created successfully.</response>
        /// <response code="401">User is not authenticated or token has expired.</response>
        /// <response code="400">Email already registered, role not found, or validation failed.</response>
        [HttpPost("user")]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateUser([FromBody] CreateAppUserRequest request, CancellationToken ct)
        {
            var command = new RegisterAppUserCommand(request.Email, request.Password, request.Name)
            {
                Role = request.Role
            };
            var result = await _mediator.Send(command, ct);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Returns the profile of the currently user ID.
        /// <param name="userId">The unique identifier of the target user ID.</param>
        /// <param name="ct">A token to monitor for cancellation requests.</param>
        /// Includes display name, email, device count, and account creation date.
        /// </summary>
        /// <returns>User profile data.</returns>
        /// <response code="200">Profile retrieved successfully.</response>
        /// <response code="401">User is not authenticated or token has expired.</response>
        /// <response code="404">Profile not found for the authenticated user.</response>
        [HttpGet("{userId:guid}/profile")]
        [ProducesResponseType(typeof(BaseResponse<UserProfileResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserProfile(Guid userId, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetUserProfileQuery(userId), ct);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Permanently deletes a user account and all associated domain profile data.
        /// This is a hard delete and cannot be undone.
        /// </summary>
        /// <param name="userId">The unique identifier of the target user account.</param>
        /// <param name="ct">A token to monitor for cancellation requests.</param>
        /// <returns>The deleted user's identifier on success.</returns>
        /// <response code="200">User account permanently deleted.</response>
        /// <response code="400">Deletion failed due to business rule violation.</response>
        /// <response code="401">User is not authenticated or token has expired.</response>
        /// <response code="404">No user found matching the provided identifier.</response>
        [HttpDelete("{userId:guid}")]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteUser([FromRoute] Guid userId, CancellationToken ct)
        {
            var result = await _mediator.Send(new DeleteUserCommand(userId), ct);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Blocks a user account, preventing all future authentication attempts.
        /// Sets an indefinite lockout period and marks the domain profile as deleted.
        /// </summary>
        /// <param name="userId">The unique identifier of the target user account.</param>
        /// <param name="ct">A token to monitor for cancellation requests.</param>
        /// <returns>The blocked user's identifier on success.</returns>
        /// <response code="200">User account blocked successfully.</response>
        /// <response code="400">Block operation failed. User may already be blocked.</response>
        /// <response code="401">User is not authenticated or token has expired.</response>
        /// <response code="404">No user found matching the provided identifier.</response>
        [HttpPost("{userId:guid}/block")]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> BlockUser([FromRoute] Guid userId, CancellationToken ct)
        {
            var result = await _mediator.Send(new BlockUserCommand(userId), ct);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Restores access for a previously blocked user account.
        /// Clears the lockout period and reactivates the domain profile.
        /// </summary>
        /// <param name="userId">The unique identifier of the target user account.</param>
        /// <param name="ct">A token to monitor for cancellation requests.</param>
        /// <returns>The unblocked user's identifier on success.</returns>
        /// <response code="200">User account unblocked successfully.</response>
        /// <response code="400">Unblock operation failed. User may already be active.</response>
        /// <response code="401">User is not authenticated or token has expired.</response>
        /// <response code="404">No user found matching the provided identifier.</response>
        [HttpPost("{userId:guid}/unblock")]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UnblockUser([FromRoute] Guid userId, CancellationToken ct)
        {
            var result = await _mediator.Send(new UnblockUserCommand(userId), ct);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Retrieves all security roles assigned to a specific user.
        /// </summary>
        /// <param name="userId">The unique identifier of the target user account as a string.</param>
        /// <param name="ct">A token to monitor for cancellation requests.</param>
        /// <returns>A list of role names assigned to the user.</returns>
        /// <response code="200">Roles retrieved successfully.</response>
        /// <response code="401">User is not authenticated or token has expired.</response>
        /// <response code="404">No user found matching the provided identifier.</response>
        [HttpGet("{userId:guid}/roles")]
        [ProducesResponseType(typeof(BaseResponse<IList<string>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserRoles([FromRoute] Guid userId, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetUserRolesQuery(userId), ct);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Retrieves all registered users with their profile summaries.
        /// </summary>
        /// <param name="ct">A token to monitor for cancellation requests.</param>
        /// <returns>List of user profiles.</returns>
        /// <response code="200">Users retrieved successfully.</response>
        /// <response code="401">User is not authenticated or token has expired.</response>
        /// <response code="404">No users found.</response>
        [HttpGet("users")]
        [ProducesResponseType(typeof(BaseResponse<PaginatedUsersResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAllUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        {
            var result = await _mediator.Send(new GetUsersQuery(page, pageSize), ct);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Updates a user's profile details. Restricted to administrators only.
        /// </summary>
        /// <param name="userId">User unique identifier.</param>
        /// <param name="request">Updated user profile data.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Updated user ID on success.</returns>
        /// <response code="200">User updated successfully.</response>
        /// <response code="400">Validation failed or user not found.</response>
        /// <response code="401">User is not authenticated.</response>
        /// <response code="403">The user does not have access rights.</response>
        [HttpPut("{userId:guid}")]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateUser([FromRoute] Guid userId, [FromBody] UpdateAppUserRequest request, CancellationToken ct)
        {
            var command = new UpdateAppUserCommand(userId, request.Name, request.AppUserId, request.IsDeleted);
            var result = await _mediator.Send(command, ct);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Creates a new device for any user. Admin only.
        /// </summary>
        /// <param name="request">Device data including target user ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Created device ID.</returns>
        /// <response code="200">Device created successfully.</response>
        /// <response code="400">Validation error or duplicate IP.</response>
        /// <response code="500">Unexpected server error.</response>
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateDevice([FromBody] DeviceRequest request, CancellationToken ct)
        {
            var command = new CreateDeviceCommand(request.Name, request.Ip, request.UserId, request.Location);
            var response = await _mediator.Send(command, ct);
            return ProcessResponse(response);
        }

        /// <summary>
        /// Updates any device in the system. Admin only.
        /// </summary>
        /// <param name="id">Device GUID.</param>
        /// <param name="request">Updated device data including target user ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Updated device ID.</returns>
        /// <response code="200">Device updated successfully.</response>
        /// <response code="401">User is not authenticated.</response>
        /// <response code="404">Device not found.</response>
        [HttpPut("devices/{deviceId:guid}")]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateDevice([FromRoute] Guid deviceId, [FromBody] DeviceRequest request, CancellationToken ct)
        {
            var command = new UpdateDeviceCommand(deviceId, request.Name, request.Ip, request.UserId, request.Location, request.IsMonitoringEnabled);
            var response = await _mediator.Send(command, ct);
            return ProcessResponse(response);
        }

        /// <summary>
        /// Deletes a device by its unique identifier. Admin only.
        /// </summary>
        /// <param name="deviceId">Device GUID to delete.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Deleted device ID on success.</returns>
        /// <response code="200">Device deleted successfully.</response>
        /// <response code="401">User is not authenticated.</response>
        /// <response code="404">Device not found.</response>
        [HttpDelete("devices/{deviceId:guid}")]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteDevice([FromRoute] Guid deviceId, CancellationToken ct)
        {
            var command = new DeleteDeviceCommand(deviceId);
            var response = await _mediator.Send(command, ct);
            return ProcessResponse(response);
        }

        /// <summary>
        /// Retrieves all monitored devices across all users.
        /// </summary>
        /// <param name="ct">A token to monitor for cancellation requests.</param>
        /// <returns>List of devices.</returns>
        /// <response code="200">Devices retrieved successfully.</response>
        /// <response code="401">User is not authenticated or token has expired.</response>
        /// <response code="404">No devices found.</response>
        [HttpGet("devices")]
        [ProducesResponseType(typeof(BaseResponse<IList<PaginatedDevicesResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDevices(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetAllDevicesQuery(), ct);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Retrieves all devices belonging to a specific user.
        /// </summary>
        /// <param name="userId">The unique identifier of the target user.</param>
        /// <param name="ct">A token to monitor for cancellation requests.</param>
        /// <returns>List of devices owned by the user.</returns>
        /// <response code="200">Devices retrieved successfully.</response>
        /// <response code="401">User is not authenticated or token has expired.</response>
        /// <response code="404">No user found matching the provided identifier.</response>
        [HttpGet("{userId:guid}/devices")]
        [ProducesResponseType(typeof(BaseResponse<IList<DeviceResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserDevices([FromRoute] Guid userId, CancellationToken ct)
        {
            var devices = await _mediator.Send(new GetUserDevicesQuery(userId), ct);
            return ProcessResponse(devices);
        }

        /// <summary>
        /// Retrieves a device by its unique identifier.
        /// </summary>
        /// <param name="deviceId">Device GUID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Device details.</returns>
        /// <response code="200">Device found.</response>
        /// <response code="401">User is not authenticated.</response>
        /// <response code="404">Device not found.</response>
        [HttpGet("devices/{deviceId:guid}")]
        [ProducesResponseType(typeof(BaseResponse<DeviceResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDeviceById([FromRoute] Guid deviceId, CancellationToken ct)
        {
            var device = await _mediator.Send(new GetDeviceByIdQuery(deviceId), ct);
            return ProcessResponse(device);
        }

        /// <summary>
        /// Retrieves a device by its IP address.
        /// </summary>
        /// <param name="deviceIp">Device IP address.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Device details.</returns>
        /// <response code="200">Device found.</response>
        /// <response code="401">User is not authenticated.</response>
        /// <response code="404">Device not found.</response>
        [HttpGet("devices/{deviceIp}")]
        [ProducesResponseType(typeof(BaseResponse<DeviceResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDeviceByIp([FromRoute] string deviceIp, CancellationToken ct)
        {
            var device = await _mediator.Send(new GetDeviceByIpQuery(deviceIp), ct);
            return ProcessResponse(device);
        }

        /// <summary>
        /// Generates a password reset token for a user. Admin only.
        /// The token is delivered to the user via email (when IEmailService is available).
        /// </summary>
        /// <param name="userId">Domain user GUID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>User ID on success. The token is not returned in the response body for security reasons.</returns>
        /// <response code="200">Reset token generated and sent successfully.</response>
        /// <response code="400">User not found.</response>
        /// <response code="401">User is not authenticated or not an admin.</response>
        [HttpPost("users/{userId:guid}/generate-reset-token")]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GenerateResetToken([FromRoute] Guid userId, CancellationToken ct)
        {
            var userEntity = await _unitOfWork.UsersRepository.GetByIdAsync(userId, ct);

            if (userEntity == null)
                return ProcessResponse(BaseIdResponse.ValidationError("UserId", ErrorCodes.UserNotFound, "User not found"));

            await _identityService.GeneratePasswordResetTokenAsync(userEntity.AppUserId, ct);

            // TODO: Once IEmailService is implemented, send the token via email instead of returning it.
            // The raw reset token is intentionally omitted from the response body to prevent credential leakage.
            return ProcessResponse(BaseIdResponse.Success(userEntity.Id));
        }

        /// <summary>
        /// Updates the polling interval for the current user's monitored devices.
        /// All devices belonging to the user will be pinged at this frequency.
        /// </summary>
        /// <param name="intervalSeconds">Polling interval in seconds (minimum 10).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>User ID on success.</returns>
        /// <response code="200">Polling interval updated successfully.</response>
        /// <response code="400">Invalid interval value.</response>
        /// <response code="401">User is not authenticated.</response>
        [HttpPut("polling-interval/{userId:guid}")]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdatePollingInterval([FromRoute] Guid userId, [FromBody] int intervalSeconds, CancellationToken ct)
        {
            var command = new UpdateUserPollingIntervalCommand(userId, intervalSeconds);
            var result = await _mediator.Send(command, ct);
            return ProcessResponse(result);
        }
    }
}