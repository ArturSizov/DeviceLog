using DeviceLog.Application.Features.Commands.AppUser;
using DeviceLog.Application.Features.Queries.AppUser;
using DeviceLog.Application.Features.Queries.User;
using DeviceLog.Contracts.Contracts.Request.AppUser;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.AppUser;
using DeviceLog.Contracts.Contracts.Response.Device;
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
    [Route("api/admin/users")] 
    [Authorize(Roles = "Admin")]
    public class AdminManagementController : BaseApiController
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdminManagementController"/> class.
        /// </summary>
        /// <param name="logger">Structured logger for administrative action tracing.</param>
        /// <param name="mediator">CQRS mediator for command and query dispatch.</param>
        public AdminManagementController(IMediator mediator)
        {
            _mediator = mediator;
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
        [HttpPost]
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
        /// Returns the profile of the currently app user ID.
        /// <param name="userAppId">The unique identifier of the target user app id.</param>
        /// <param name="ct">A token to monitor for cancellation requests.</param>
        /// Includes display name, email, device count, and account creation date.
        /// </summary>
        /// <returns>User profile data.</returns>
        /// <response code="200">Profile retrieved successfully.</response>
        /// <response code="401">User is not authenticated or token has expired.</response>
        /// <response code="404">Profile not found for the authenticated user.</response>
        [HttpGet("{userAppId:guid}/app/profile")]
        [ProducesResponseType(typeof(BaseResponse<UserProfileResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserProfileAppId(Guid userAppId, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetByAppUserIdQuery(userAppId), ct);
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
        [HttpGet]
        [ProducesResponseType(typeof(BaseResponse<IList<UserProfileResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllUsers(CancellationToken ct)
        {
            var users = await _mediator.Send(new GetAllUsersQuery(), ct);
            return ProcessResponse(users);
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
        [ProducesResponseType(typeof(BaseResponse<IList<DeviceResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllDevices(CancellationToken ct)
        {
            var devices = await _mediator.Send(new GetAllDevicesQuery(), ct);
            return ProcessResponse(devices);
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
        /// Retrieves all devices belonging to a user identified by their identity AppUserId.
        /// </summary>
        /// <param name="appUserId">Identity user GUID from ASP.NET Core Identity.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Collection of devices for the specified user.</returns>
        /// <response code="200">Devices retrieved successfully.</response>
        /// <response code="401">User is not authenticated.</response>
        /// <response code="404">User not found.</response>
        [HttpGet("{appUserId:guid}/app/devices")]
        [ProducesResponseType(typeof(BaseResponse<IList<DeviceResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAppUserDevices([FromRoute] Guid appUserId, CancellationToken ct)
        {
            var devices = await _mediator.Send(new GetByAppUserIdQuery(appUserId), ct);
            return ProcessResponse(devices);
        }

        /// <summary>
        /// Updates a user's profile details. Restricted to administrators only.
        /// </summary>
        /// <param name="id">User unique identifier.</param>
        /// <param name="request">Updated user profile data.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Updated user ID on success.</returns>
        /// <response code="200">User updated successfully.</response>
        /// <response code="400">Validation failed or user not found.</response>
        /// <response code="401">User is not authenticated.</response>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateUser([FromRoute] Guid id, [FromBody] UpdateAppUserRequest request, CancellationToken ct)
        {
            var command = new UpdateAppUserCommand(id, request.Name, request.AppUserId, request.IsDeleted);
            var result = await _mediator.Send(command, ct);
            return ProcessResponse(result);
        }
    }
}