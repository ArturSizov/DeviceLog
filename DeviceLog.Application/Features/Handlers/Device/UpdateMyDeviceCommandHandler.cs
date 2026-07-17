using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Errors;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.Device
{
    /// <summary>
    /// Command handler responsible for executing the business workflow to safely update a my network device.
    /// Implements the MediatR <see cref="IRequestHandler{TRequest, TResponse}"/> contract.
    /// </summary>
    public class UpdateMyDeviceCommandHandler : IRequestHandler<UpdateMyDeviceCommand, BaseIdResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateMyDeviceCommandHandler"/> class.
        /// </summary>
        public UpdateMyDeviceCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Handles the incoming device updating request packet.
        /// Relies on prior pipeline validator checks to ensure the asset safely exists before removal.
        /// </summary>
        public async Task<BaseIdResponse> Handle(UpdateMyDeviceCommand request, CancellationToken ct)
        {
            var device = await _unitOfWork.DevicesRepository.GetByIdAsync(request.Id, ct);

            if (device == null)
                return BaseIdResponse.ValidationError("Device", ErrorCodes.DeviceNotFound, "Device not found");

            if (device.UserId != request.UserId)
                return BaseIdResponse.ValidationError("Device", ErrorCodes.DeviceNotFound, "Device not found");

            var existingDevice = await _unitOfWork.DevicesRepository.GetDeviceByIpAsync(request.Ip, ct);
            if (existingDevice != null && existingDevice.Id != request.Id)
                return BaseIdResponse.ValidationError("Ip", ErrorCodes.DeviceAlreadyExists, "Device with this IP address already exists");

            var isUpdated = await _unitOfWork.DevicesRepository.UpdateFieldsAsync(
                request.Id, request.Name, request.Ip,
                device.UserId, request.Location, request.IsMonitoringEnabled, ct);

            if (!isUpdated)
                return BaseIdResponse.Failure("Failed to update device");

            return BaseIdResponse.Success(request.Id);
        }
    }
}