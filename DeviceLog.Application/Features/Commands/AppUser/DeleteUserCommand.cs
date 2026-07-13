using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.AppUser
{
    /// <summary>
    /// Command to soft-delete a user account.
    /// </summary>
    public record DeleteUserCommand(Guid UserId) : IRequest<BaseIdResponse>;
}
