using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.AppUser
{
    /// <summary>
    /// Command to restore access for a previously blocked user account.
    /// Clears the lockout period and reactivates the domain profile.
    /// Admin only.
    /// </summary>
    /// <param name="UserId">Domain user GUID to unblock.</param>
    public record UnblockUserCommand(Guid UserId) : IRequest<BaseIdResponse>;

}
