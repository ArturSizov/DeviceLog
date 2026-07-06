using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.User
{
    /// <summary>
    /// Command contract for modifying the operational registry fields of an existing user profile record.
    /// Returns a standardized <see cref="BaseIdResponse"/> confirming transaction lifecycle state modification completion.
    /// </summary>
    public record UpdateUserCommand(Guid Id, string Name, Guid AppUserId, bool IsDeleted) : IRequest<BaseIdResponse>;
}

