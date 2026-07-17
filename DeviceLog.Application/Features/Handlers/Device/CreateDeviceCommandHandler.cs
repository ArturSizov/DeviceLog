using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Errors;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.Device
{
    /// <summary>
    /// Command handler responsible for executing the business workflow to provision and register a new admin network device.
    /// Implements the MediatR <see cref="IRequestHandler{TRequest, TResponse}"/> contract.
    /// </summary>
    public class CreateDeviceCommandHandler : IRequestHandler<CreateDeviceCommand, BaseIdResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDeviceCommandHandler"/> class.
        /// </summary>
        /// <param name="unitOfWork">The centralized unit of work abstraction managing underlying infrastructure repositories.</param>
        public CreateDeviceCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Handles the incoming device creation request packet. 
        /// Enforces network uniqueness validation constraints and persists the new entity atomically.
        /// </summary>
        /// <param name="request">The incoming command model carrying device metadata parameters.</param>
        /// <param name="ct">A token to monitor for execution cancellation requests.</param>
        /// <returns>A standardized <see cref="BaseIdResponse"/> containing the newly allocated identifier on success, or error collections on failure.</returns>
        public async Task<BaseIdResponse> Handle(CreateDeviceCommand request, CancellationToken ct)
        {
            var existingDevice = await _unitOfWork.DevicesRepository.GetDeviceByIpAsync(request.Ip, ct);

            if (existingDevice != null)
                return BaseIdResponse.ValidationError("Ip", ErrorCodes.DeviceAlreadyExists, "Device with this IP address already exists");

            var newDeviceId = await _unitOfWork.DevicesRepository.CreateAsync(
                request.Name, request.Ip, request.UserId, request.Location, request.IsMonitoringEnabled, ct);

            if (!await _unitOfWork.CompleteAsync(ct))
                return BaseIdResponse.Failure("Failed to persist the device record to the database");

            return BaseIdResponse.Success(newDeviceId);
        }
    }
}