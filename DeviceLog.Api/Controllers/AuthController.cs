using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Features.Commands.AppUser;
using DeviceLog.Application.Features.Commands.User;
using DeviceLog.Contracts.Contracts.Request.User;
using DeviceLog.Contracts.Contracts.Response;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LoginRequest = DeviceLog.Contracts.Contracts.Request.User.LoginRequest;
using ResetPasswordRequest = DeviceLog.Contracts.Contracts.Request.User.ResetPasswordRequest;

namespace DeviceLog.Api.Controllers
{
    /// <summary>
    /// Handles user authentication and registration workflows.
    /// Provides endpoints for login and account creation without requiring prior authorization.
    /// </summary>
    [Route("api/auth")]
    public class AuthController : BaseApiController
    {
        private readonly IMediator _mediator;
        private readonly IIdentityService _identityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthController"/> class.
        /// </summary>
        /// <param name="identityService">Structured logger for authentication event tracing.</param>
        /// <param name="mediator">CQRS mediator for command and query dispatch.</param>
        public AuthController(IMediator mediator, IIdentityService identityService)
        {
            _mediator = mediator;
            _identityService = identityService;
        }

        /// <summary>
        /// Authenticates a user with email and password, returning a secure JWT token upon success.
        /// </summary>
        /// <param name="request">The login request containing the user's registered email and plain-text password.</param>
        /// <returns>
        /// A unified response wrapper containing the access token, user identifier, assigned roles, and token expiration timestamp.
        /// </returns>
        /// <response code="200">Authentication succeeded. Returns <see cref="LoginResponse"/> with JWT token and user metadata.</response>
        /// <response code="400">The request payload failed validation constraints or a business rule was violated.</response>
        /// <response code="401">The provided email or password is incorrect. Returns structured validation errors.</response>
        [HttpPost("login")]
        [ProducesResponseType(typeof(BaseResponse<LoginResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var command = new LoginUserCommand(request.Email, request.Password);
            var result = await _mediator.Send(command);

            return ProcessResponse(result);
        }

        /// <summary>
        /// Registers a new user account with the specified email, password, and name.
        /// Creates both identity authentication record and domain user profile in a single atomic operation.
        /// </summary>
        /// <param name="request">The registration request containing the new user's email, password, and display name.</param>
        /// <returns>
        /// A unified response wrapper containing the newly created user's unique identifier on success.
        /// </returns>
        /// <response code="200">Registration succeeded. Returns the new user's GUID.</response>
        /// <response code="400">
        /// Registration failed due to validation errors such as: email already registered, password too short, 
        /// or role not found in the system.
        /// </response>
        [HttpPost("register")]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] RegisterUserRequest request)
        {
            var command = new RegisterAppUserCommand(request.Email, request.Password, request.Name);
            var result = await _mediator.Send(command);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Resets user password using a valid reset token and email. No authentication required.
        /// </summary>
        /// <param name="request">Email, reset token, and new password.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>User ID on success.</returns>
        /// <response code="200">Password reset successfully.</response>
        /// <response code="400">Invalid email, expired token, or weak password.</response>
        [HttpPost("reset-password")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken ct)
        {
            var result = await _identityService.ResetPasswordByEmailAsync(request.Email, request.Token, request.NewPassword);
            return ProcessResponse(result);
        }
    }
}