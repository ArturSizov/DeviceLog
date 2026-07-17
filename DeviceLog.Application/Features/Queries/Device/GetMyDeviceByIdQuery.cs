using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.Device;
using MediatR;

namespace DeviceLog.Application.Features.Queries.Device
{
    /// <summary>
    /// Query contract for retrieving a single network device by its my device Id.
    /// </summary>
    /// <param name="Id">The target network IP address string to search for.</param>
    public record GetMyDeviceByIdQuery(Guid UserId, Guid Id) : IRequest<BaseResponse<DeviceResponse>>;
}
