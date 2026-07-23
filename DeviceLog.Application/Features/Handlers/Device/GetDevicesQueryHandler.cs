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
    /// Handles retrieval of all devices across all users for the admin panel.
    /// </summary>
    public class GetDevicesQueryHandler : IRequestHandler<GetDevicesQuery, BaseResponse<IEnumerable<DeviceResponse>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDevicesQueryHandler"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for domain data access.</param>
        public GetDevicesQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        /// <summary>
        /// Retrieves all devices in the system with owner information.
        /// </summary>
        /// <param name="request">Empty query.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Collection of devices with owner details.</returns>
        public async Task<BaseResponse<IEnumerable<DeviceResponse>>> Handle(GetDevicesQuery request, CancellationToken ct)
        {
            if(request.UserId == null)
                return BaseResponse<IEnumerable<DeviceResponse>>.ValidationError("UserId", ErrorCodes.UserNotFound, "User not found");

            var devices = await _unitOfWork.DevicesRepository.GetByUserIdAsync(request.UserId.Value, ct);

            var result = devices.Select(d => d.ToResponse());

            return BaseResponse<IEnumerable<DeviceResponse>>.Success(result);
        }
    }
}