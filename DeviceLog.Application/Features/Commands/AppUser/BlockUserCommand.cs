using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.AppUser
{
    /// <summary>
    /// Command to block a user account, preventing all future authentication attempts.
    /// Sets indefinite lockout and marks domain profile as deleted.
    /// </summary>
    /// <param name="UserId">Unique identifier of the target user.</param>
    public record BlockUserCommand(Guid UserId) : IRequest<BaseIdResponse>;

}
