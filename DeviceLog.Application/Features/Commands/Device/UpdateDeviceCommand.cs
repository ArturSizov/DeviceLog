using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.Device
{
    /// <summary>
    /// Command contract for upadting an existing network device by its identifier.
    /// Returns a standard <see cref="BaseIdResponse"/> containing the deleted record tracker.
    /// </summary>
    public record UpdateDeviceCommand(Guid Id, string Name, string Ip, Guid? UserId, string? Location, bool IsMonitoringEnabled) : IRequest<BaseIdResponse>;
}
