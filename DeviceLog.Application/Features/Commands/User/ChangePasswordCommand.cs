using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.User
{
    /// <summary>
    /// Command to change the authenticated user's password.
    /// </summary>
    public record ChangePasswordCommand(Guid UserId, string CurrentPassword, string NewPassword) : IRequest<BaseIdResponse>;
}
