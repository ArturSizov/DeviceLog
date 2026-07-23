using DeviceLog.Application.Features.Queries.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Application.Mappers;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.AppUser;
using DeviceLog.Contracts.Contracts.Response.Device;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.Device
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetAllDevicesQueryHandler"/> class.
    /// </summary>
    /// <param name="unitOfWork">Unit of work for domain data access.</param>
     public class GetAllDevicesQueryHandler : IRequestHandler<GetAllDevicesQuery, BaseResponse<PaginatedDevicesResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAllDevicesQueryHandler"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for domain data access.</param>
        public GetAllDevicesQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        /// <summary>
        /// Retrieves all devices in the system with owner information.
        /// </summary>
        /// <param name="request">Empty query.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Collection of devices with owner details.</returns>
        public async Task<BaseResponse<PaginatedDevicesResponse>> Handle(GetAllDevicesQuery request, CancellationToken ct)
        {
            var (devices, totalCount) = await _unitOfWork.DevicesRepository.GetDevicesPaginatedAsync(request.Page, request.PageSize, ct);

            var response = new PaginatedDevicesResponse
            {
                Items = devices.Select(d => d.ToAdminResponse()),
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize
            };

            return BaseResponse<PaginatedDevicesResponse>.Success(response);
        }
    }
}