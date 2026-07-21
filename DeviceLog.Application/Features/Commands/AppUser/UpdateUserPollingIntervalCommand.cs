using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.AppUser
{
    /// <summary>
    /// Command to update the polling interval for the current user's monitored devices
    /// </summary>
    /// <param name="UserId"></param>
    /// <param name="Seconds"></param>
    public record UpdateUserPollingIntervalCommand(Guid UserId, int Seconds) : IRequest<BaseIdResponse>;
}
