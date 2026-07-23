using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.User
{
    /// <summary>
    /// Command to change the current authenticated user's password.
    /// Requires the current password for verification.
    /// Implements <see cref="IContainsPassword"/> to prevent logging of sensitive data.
    /// </summary>
    /// <param name="UserId">Domain user GUID from the JWT token.</param>
    /// <param name="CurrentPassword">Current password for verification.</param>
    /// <param name="NewPassword">New password to set.</param>
    public record ChangePasswordCommand(Guid UserId, string CurrentPassword, string NewPassword) : IRequest<BaseIdResponse>, IContainsPassword;
}
