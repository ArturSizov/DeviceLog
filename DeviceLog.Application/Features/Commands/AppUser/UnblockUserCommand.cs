using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.AppUser
{
    /// <summary>
    /// Command to restore access for a previously blocked user account.
    /// Clears lockout and reactivates domain profile.
    /// </summary>
    /// <param name="UserId">Unique identifier of the target user.</param>
    public record UnblockUserCommand(Guid UserId) : IRequest<BaseIdResponse>;

}
