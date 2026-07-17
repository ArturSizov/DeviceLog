using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.Device;
using MediatR;

namespace DeviceLog.Application.Features.Queries.Device
{
    /// <summary>
    /// Query contract for retrieving a single my network device by its unique IP address.
    /// </summary>
    /// <param name="Ip">The target network IP address string to search for.</param>
    public record GetMyDeviceByIpQuery(Guid UserId, string Ip) : IRequest<BaseResponse<DeviceResponse>>;
}
