using DeviceLog.Application.Features.Queries.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Application.Mappers;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.Device;
using DeviceLog.Contracts.Errors;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.Device
{
    /// <summary>
    /// Query handler responsible for processing the business workflow to retrieve a single network my device by id.
    /// Implements the MediatR <see cref="IRequestHandler{TRequest, TResponse}"/> contract for clean CQRS read separation.
    /// </summary>
    public class GetMyDeviceByIdQueryHandler : IRequestHandler<GetMyDeviceByIdQuery, BaseResponse<DeviceResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMyDeviceByIdQueryHandler"/> class.
        /// </summary>
        /// <param name="unitOfWork">The centralized operational abstraction managing database repositories access.</param>
        public GetMyDeviceByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Handles the incoming query packet. 
        /// Fetches pure domain my device models from the repository and projects them safely into lightweight data transfer objects.
        /// </summary>
        /// <param name="request">The incoming query contract carrying the target network IP address string.</param>
        /// <param name="ct">A token to monitor for execution cancellation requests.</param>
        /// <returns>A standardized <see cref="BaseResponse{T}"/> wrapping the mapped <see cref="DeviceResponse"/> record if found.</returns>
        public async Task<BaseResponse<DeviceResponse>> Handle(GetMyDeviceByIdQuery request, CancellationToken ct)
        {
            var device = await _unitOfWork.DevicesRepository.GetByIdAsync(request.Id, ct);

            if (device == null)
                return BaseResponse<DeviceResponse>.ValidationError("Device", ErrorCodes.DeviceNotFound, "Device not found");

            if (device.UserId != request.UserId)
                return BaseResponse<DeviceResponse>.ValidationError("Device", ErrorCodes.DeviceNotFound, "Device not found");

            var deviceDto = device.ToResponse();

            return BaseResponse<DeviceResponse>.Success(deviceDto);
        }

    }
}