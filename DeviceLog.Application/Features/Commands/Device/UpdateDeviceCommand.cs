using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.Device
{
    /// <summary>
    /// Command to update any device in the system. Admin only.
    /// Allows changing the device owner via <paramref name="UserId"/>.
    /// </summary>
    /// <param name="Id">Device GUID to update.</param>
    /// <param name="Name">Updated device name.</param>
    /// <param name="Ip">Updated device IP address.</param>
    /// <param name="UserId">New owner's identity user GUID. Nullable for validation purposes.</param>
    /// <param name="Location">Updated physical or logical location. Optional.</param>
    /// <param name="IsMonitoringEnabled">Whether background ping monitoring is active.</param>
    public record UpdateDeviceCommand(Guid Id, string Name, string Ip, Guid? UserId, string? Location, bool IsMonitoringEnabled) : IRequest<BaseIdResponse>;
}
