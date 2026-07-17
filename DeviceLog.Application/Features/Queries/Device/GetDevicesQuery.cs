using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.Device;
using MediatR;

namespace DeviceLog.Application.Features.Queries.Device
{
    /// <summary>
    /// Query to retrieve all devices in the system.
    /// </summary>
    public record GetDevicesQuery(Guid? UserId) : IRequest<BaseResponse<IEnumerable<DeviceResponse>>>;
}
