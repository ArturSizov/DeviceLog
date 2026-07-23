using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.User
{
    /// <summary>
    /// Command to authenticate a user by email and password.
    /// Implements <see cref="IContainsPassword"/> to prevent logging of sensitive data.
    /// </summary>
    /// <param name="Email">Registered email address.</param>
    /// <param name="Password">Account password.</param>
    public record LoginUserCommand(string Email, string Password) : IRequest<BaseResponse<LoginResponse>>, IContainsPassword;
}

