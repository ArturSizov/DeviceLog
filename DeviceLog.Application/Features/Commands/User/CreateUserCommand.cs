using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.User
{
    /// <summary>
    /// Command contract for registering and provisioning a new user profile registry record.
    /// Returns a standardized <see cref="BaseIdResponse"/> containing the newly allocated profile tracking identifier.
    /// </summary>
    public record CreateUserCommand(string Name, Guid AppUserId) : IRequest<BaseIdResponse>;
}

