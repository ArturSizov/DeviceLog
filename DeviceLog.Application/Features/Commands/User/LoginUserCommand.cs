using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.User
{
    // <summary>
    /// Represents a command contract initialized to request user authentication sequences.
    /// Encapsulates the credentials required to verify corporate identity parameters and issue secure access payloads.
    /// </summary>
    /// <param name="Email">The unique email communication address registered to the targeting identity entity.</param>
    /// <param name="Password">The plain-text raw cryptographic password sequence provided for downstream verification signatures.</param>
    public record LoginUserCommand(string Email, string Password) : IRequest<BaseResponse<LoginResponse>>;
}

