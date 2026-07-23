using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.Device
{
    /// <summary>
    /// Command to create a new device for any user. Admin only.
    /// </summary>
    /// <param name="Name">Device name.</param>
    /// <param name="Ip">Device IP address (IPv4 or IPv6).</param>
    /// <param name="UserId">Identity user GUID who will own the device. Nullable for validation purposes.</param>
    /// <param name="Location">Physical or logical location. Optional.</param>
    /// <param name="IsMonitoringEnabled">Whether background ping monitoring is active. Default: true.</param>
    public record CreateDeviceCommand(string Name, string Ip, Guid? UserId, string? Location, bool IsMonitoringEnabled = true) : IRequest<BaseIdResponse>;
}
