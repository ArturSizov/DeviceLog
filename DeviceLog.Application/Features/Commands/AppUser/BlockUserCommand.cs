using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.AppUser
{
    /// <summary>
    /// Command to block a user account, preventing all future authentication attempts.
    /// Sets an indefinite lockout period and marks the domain profile as deleted.
    /// Admin only.
    /// </summary>
    /// <param name="UserId">Domain user GUID to block.</param>
    public record BlockUserCommand(Guid UserId) : IRequest<BaseIdResponse>;

}
