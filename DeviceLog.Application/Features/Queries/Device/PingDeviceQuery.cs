using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Queries.Device
{
    /// <summary>
    /// Query to ping a device by its IP address and check network availability.
    /// Does not require the device to be registered in the system — useful for diagnostics.
    /// </summary>
    /// <param name="Ip">Device IP address to ping.</param>
    public record PingDeviceQuery(string Ip) : IRequest<BaseResponse<DevicePingResponse>>;
}
