using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Errors;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.Device
{
    /// <summary>
    /// Command handler responsible for executing the business workflow to safely delete a network device.
    /// Implements the MediatR <see cref="IRequestHandler{TRequest, TResponse}"/> contract.
    /// </summary>
    public class DeleteDeviceCommandHandler : IRequestHandler<DeleteDeviceCommand, BaseIdResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteDeviceCommandHandler"/> class.
        /// </summary>
        public DeleteDeviceCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Handles the incoming device deletion request packet.
        /// Relies on prior pipeline validator checks to ensure the asset safely exists before removal.
        /// </summary>
        public async Task<BaseIdResponse> Handle(DeleteDeviceCommand request, CancellationToken ct)
        {
            var device = await _unitOfWork.DevicesRepository.GetByIdAsync(request.DeviceId, ct);

            if (device == null)
                return BaseIdResponse.ValidationError("Device", ErrorCodes.DeviceNotFound, "Device not found");

            await _unitOfWork.DevicesRepository.DeleteAsync(request.DeviceId, ct);

            if (!await _unitOfWork.CompleteAsync(ct))
                return BaseIdResponse.Failure("Failed to delete device to the database");

            return BaseIdResponse.Success(request.DeviceId);
        }
    }
}