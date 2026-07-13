using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.DTO.Device;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DeviceLog.Api.Controllers
{
    /// <summary>
    /// Manages network device infrastructure lifecycle operations and provisioning tasks.
    /// </summary>
    public class DevicesController : BaseApiController
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="DevicesController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR hub instance decoupling the API layer from handlers execution context.</param>
        public DevicesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Provisions and registers a new network device asset within the monitoring system.
        /// </summary>
        /// <param name="dto">The inbound request data transfer object configuration envelope payload.</param>
        /// <param name="ct">A token to monitor for remote operation cancellation requests.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> mapping: 
        /// HTTP 200 OK with the generated tracking Guid token on success, 
        /// or HTTP 400 Bad Request if validation rules fail or the IP address overlaps.
        /// </returns>
        [HttpPost]
        [ProducesResponseType(typeof(BaseIdResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateDeviceDto dto, CancellationToken ct)
        {
            var command = new CreateDeviceCommand(dto.Name, dto.Ip, dto.UserId, dto.Location);

            var response = await _mediator.Send(command, ct);

            return ProcessResponse(response);
        }
    }
}
