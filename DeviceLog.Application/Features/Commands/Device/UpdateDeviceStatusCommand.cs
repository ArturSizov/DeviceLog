using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.Device
{
    /// <summary>
    /// Command contract for upadting an existing network device status by its identifier.
    /// Returns a standard <see cref="BaseIdResponse"/> containing the deleted record tracker.
    /// </summary>
    public record UpdateDeviceStatusCommand(Guid Id, bool IsOnline) : IRequest<BaseIdResponse>;
}
