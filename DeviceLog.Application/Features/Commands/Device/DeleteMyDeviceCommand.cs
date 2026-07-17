using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.Device
{
    /// <summary>
    /// Command contract for deleting an existing my network device by its identifier.
    /// Returns a standard <see cref="BaseIdResponse"/> containing the deleted record tracker.
    /// </summary>
    public record DeleteMyDeviceCommand(Guid DeviceId, Guid UserId) : IRequest<BaseIdResponse>;
}
