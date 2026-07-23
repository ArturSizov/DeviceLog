using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.Device
{
    /// <summary>
    /// Command to delete a device owned by the current authenticated user.
    /// Ownership is verified in the handler.
    /// </summary>
    /// <param name="DeviceId">Device GUID to delete.</param>
    /// <param name="UserId">Current user's domain ID, taken from the JWT token.</param>
    public record DeleteMyDeviceCommand(Guid DeviceId, Guid UserId) : IRequest<BaseIdResponse>;
}
