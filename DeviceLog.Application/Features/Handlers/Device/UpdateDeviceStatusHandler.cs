using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.Device
{
    /// <summary>
    /// Command handler responsible for executing the business workflow to safely update status a network device.
    /// Implements the MediatR <see cref="IRequestHandler{TRequest, TResponse}"/> contract.
    /// </summary>
    public class UpdateDeviceStatusHandler : IRequestHandler<UpdateDeviceStatusCommand, BaseIdResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteDeviceHandler"/> class.
        /// </summary>
        public UpdateDeviceStatusHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Handles the incoming device updating request packet.
        /// Relies on prior pipeline validator checks to ensure the asset safely exists before removal.
        /// </summary>
        public async Task<BaseIdResponse> Handle(UpdateDeviceStatusCommand request, CancellationToken ct)
        {
            var isUpdated = await _unitOfWork.DevicesRepository.UpdateStatusAsync(request.Id, request.IsOnline, ct);

            if (!isUpdated)
                return BaseIdResponse.Failure("Failed to update. The device was not found or has been removed.");

            return BaseIdResponse.Success(request.Id);
        }
    }
}