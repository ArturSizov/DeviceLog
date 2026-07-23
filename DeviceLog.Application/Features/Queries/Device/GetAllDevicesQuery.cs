using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.AppUser;
using MediatR;

namespace DeviceLog.Application.Features.Queries.Device
{
    /// <summary>
    /// Query to retrieve all devices in the system. Admin only.
    /// </summary>
    public record GetAllDevicesQuery(int Page = 1, int PageSize = 20) : IRequest<BaseResponse<PaginatedDevicesResponse>>;
}
