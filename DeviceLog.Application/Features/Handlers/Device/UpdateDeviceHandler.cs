using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.Device
{
    /// <summary>
    /// Command handler responsible for executing the business workflow to safely update a network device.
    /// Implements the MediatR <see cref="IRequestHandler{TRequest, TResponse}"/> contract.
    /// </summary>
    public class UpdateDeviceHandler : IRequestHandler<UpdateDeviceCommand, BaseIdResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteDeviceHandler"/> class.
        /// </summary>
        public UpdateDeviceHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Handles the incoming device updating request packet.
        /// Relies on prior pipeline validator checks to ensure the asset safely exists before removal.
        /// </summary>
        public async Task<BaseIdResponse> Handle(UpdateDeviceCommand request, CancellationToken ct)
        {
            var isUpdated = await _unitOfWork.DevicesRepository.UpdateFieldsAsync(request.Id, request.Name,request.Ip, 
                request.UserId, request.Location, request.IsMonitoringEnabled,ct);

            if (!isUpdated)
                return BaseIdResponse.Failure("Failed to update. The device was not found or has been removed.");

            return BaseIdResponse.Success(request.Id);
        }
    }
}