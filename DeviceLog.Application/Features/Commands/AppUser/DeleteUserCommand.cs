using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.AppUser
{
    /// <summary>
    /// Command to permanently delete a user account and all associated domain profile data.
    /// This is a hard delete and cannot be undone. Admin only.
    /// </summary>
    /// <param name="UserId">Domain user GUID to delete.</param>
    public record DeleteUserCommand(Guid UserId) : IRequest<BaseIdResponse>;
}
