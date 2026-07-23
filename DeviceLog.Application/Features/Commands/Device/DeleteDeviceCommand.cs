using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.Device
{
    /// <summary>
    /// Command contract for deleting an existing network device by its identifier.
    /// Returns a standard <see cref="BaseIdResponse"/> containing the deleted record tracker.
    /// </summary>
    /// <param name="DeviceId">Device GUID to delete.</param>
    public record DeleteDeviceCommand(Guid DeviceId) : IRequest<BaseIdResponse>;
}