using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.Device
{
    /// <summary>
    /// Command to update a device owned by the current authenticated user.
    /// Ownership is verified in the handler — <paramref name="UserId"/> is taken from the JWT token, not the request body.
    /// </summary>
    /// <param name="Id">Device GUID to update.</param>
    /// <param name="Name">Updated device name.</param>
    /// <param name="Ip">Updated device IP address.</param>
    /// <param name="UserId">Current user's domain ID from the JWT token. Used only for ownership verification, cannot change owner.</param>
    /// <param name="Location">Updated physical or logical location. Optional.</param>
    /// <param name="IsMonitoringEnabled">Whether background ping monitoring is active.</param>
    public record UpdateMyDeviceCommand(Guid Id, string Name, string Ip, Guid UserId, string? Location, bool IsMonitoringEnabled) : IRequest<BaseIdResponse>;
}
