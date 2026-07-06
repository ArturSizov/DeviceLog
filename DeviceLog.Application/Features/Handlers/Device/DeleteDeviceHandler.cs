using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.Device
{
    /// <summary>
    /// Command handler responsible for executing the business workflow to safely delete a network device.
    /// Implements the MediatR <see cref="IRequestHandler{TRequest, TResponse}"/> contract.
    /// </summary>
    public class DeleteDeviceHandler : IRequestHandler<DeleteDeviceCommand, BaseIdResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteDeviceHandler"/> class.
        /// </summary>
        public DeleteDeviceHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Handles the incoming device deletion request packet.
        /// Relies on prior pipeline validator checks to ensure the asset safely exists before removal.
        /// </summary>
        public async Task<BaseIdResponse> Handle(DeleteDeviceCommand request, CancellationToken ct)
        {
            await _unitOfWork.DevicesRepository.DeleteAsync(request.Id, ct);

            return BaseIdResponse.Success(request.Id);
        }
    }
}