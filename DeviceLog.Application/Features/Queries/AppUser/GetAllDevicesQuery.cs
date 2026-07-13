using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.Device;
using MediatR;

namespace DeviceLog.Application.Features.Queries.AppUser
{
    // Application/Features/Queries/Device/GetAllDevicesQuery.cs
    /// <summary>
    /// Query to retrieve all devices in the system. Admin only.
    /// </summary>
    public record GetAllDevicesQuery : IRequest<BaseResponse<IEnumerable<DeviceResponse>>>;
}
