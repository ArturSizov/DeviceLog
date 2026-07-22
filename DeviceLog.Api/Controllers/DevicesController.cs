using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Features.Queries.Device;
using DeviceLog.Application.Interfaces.Services;
using DeviceLog.Contracts.Contracts.Request.Device;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.Device;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DeviceLog.Api.Controllers
{
    /// <summary>
    /// Manages network device infrastructure lifecycle operations and provisioning tasks.
    /// </summary>
    [Route("api/devices")]
    [Authorize]
    public class DevicesController : BaseApiController
    {
        private readonly IMediator _mediator;
        private readonly ISecurityService _securityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DevicesController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR hub instance decoupling the API layer from handlers execution context.</param>
        public DevicesController(IMediator mediator, ISecurityService securityService)
        {
            _mediator = mediator;
            _securityService = securityService;
        }


        /// <summary>
        /// Creates a new device for the current authenticated user.
        /// </summary>
        /// <param name="request">Device data. UserId is taken from the JWT token.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Created device ID.</returns>
        /// <response code="200">Device created successfully.</response>
        /// <response code="400">Validation error or duplicate IP.</response>
        /// <response code="500">Unexpected server error.</response>
        [HttpPost]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateDevice([FromBody] MyDeviceRequest request, CancellationToken ct)
        {
            var userId = await _securityService.GetCurrentUserIdAsync(ct);
            var command = new CreateDeviceCommand(request.Name, request.Ip, userId, request.Location);
            var response = await _mediator.Send(command, ct);
            return ProcessResponse(response);
        }

        /// <summary>
        /// Updates a device owned by the current authenticated user.
        /// </summary>
        /// <param name="id">Device GUID.</param>
        /// <param name="request">Updated device data. UserId is taken from the JWT token.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Updated device ID.</returns>
        /// <response code="200">Device updated successfully.</response>
        /// <response code="401">User is not authenticated.</response>
        /// <response code="404">Device not found or not owned by the user.</response>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateDevice([FromRoute] Guid id, [FromBody] MyDeviceRequest request, CancellationToken ct)
        {
            var userId = await _securityService.GetCurrentUserIdAsync(ct);
            var command = new UpdateMyDeviceCommand(id, request.Name, request.Ip, userId, request.Location, request.IsMonitoringEnabled);
            var response = await _mediator.Send(command, ct);
            return ProcessResponse(response);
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
        [HttpGet("{deviceId:guid}")]
        [ProducesResponseType(typeof(BaseResponse<DeviceResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDeviceById([FromRoute] Guid deviceId, CancellationToken ct)
        {
            var userId = await _securityService.GetCurrentUserIdAsync(ct);
            var device = await _mediator.Send(new GetMyDeviceByIdQuery(userId, deviceId), ct);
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
        [HttpGet("{deviceIp}")]
        [ProducesResponseType(typeof(BaseResponse<DeviceResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDeviceByIp([FromRoute] string deviceIp, CancellationToken ct)
        {
            var userId = await _securityService.GetCurrentUserIdAsync(ct);
            var device = await _mediator.Send(new GetMyDeviceByIpQuery(userId, deviceIp), ct);
            return ProcessResponse(device);
        }

        /// <summary>
        /// Retrieves all monitored devices across all users.
        /// </summary>
        /// <param name="ct">A token to monitor for cancellation requests.</param>
        /// <returns>List of devices.</returns>
        /// <response code="200">Devices retrieved successfully.</response>
        /// <response code="401">User is not authenticated or token has expired.</response>
        /// <response code="404">No devices found.</response>
        [HttpGet]
        [ProducesResponseType(typeof(BaseResponse<IList<DeviceResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDevices(CancellationToken ct)
        {
            var userId = await _securityService.GetCurrentUserIdAsync(ct);
            var result = await _mediator.Send(new GetDevicesQuery(userId), ct);
            return ProcessResponse(result);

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
        [HttpDelete("{deviceId:guid}")]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteDevice([FromRoute] Guid deviceId, CancellationToken ct)
        {
            var userId = await _securityService.GetCurrentUserIdAsync(ct);
            var command = new DeleteMyDeviceCommand(deviceId, userId);
            var response = await _mediator.Send(command, ct);
            return ProcessResponse(response);
        }

        /// <summary>
        /// Pings a device by IP address to check its network availability.
        /// Does not require device registration — useful for diagnostics before adding to the system.
        /// </summary>
        /// <param name="ip">IP address to ping.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Online status and ping latency.</returns>
        /// <response code="200">Ping completed successfully.</response>
        /// <response code="400">Invalid IP address format.</response>
        [HttpGet("ping/{ip}")]
        [AllowAnonymous]
        [EnableRateLimiting("ping")]
        [ProducesResponseType(typeof(BaseResponse<DevicePingResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PingDevice([FromRoute] string ip, CancellationToken ct)
        {
            var result = await _mediator.Send(new PingDeviceQuery(ip), ct);
            return ProcessResponse(result);
        }
    }
}
