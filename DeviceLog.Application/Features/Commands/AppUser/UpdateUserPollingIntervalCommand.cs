using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.AppUser
{
    /// <summary>
    /// Command to update the polling interval for the current user's monitored devices.
    /// All devices belonging to the user will be pinged at this frequency.
    /// </summary>
    /// <param name="UserId">Domain user GUID from the JWT token.</param>
    /// <param name="Seconds">Polling interval in seconds. Must be at least 10.</param>
    public record UpdateUserPollingIntervalCommand(Guid UserId, int Seconds) : IRequest<BaseIdResponse>;
}
