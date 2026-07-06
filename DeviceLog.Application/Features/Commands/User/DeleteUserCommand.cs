using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.User
{
    /// <summary>
    /// Command contract for permanently purging an existing user profile from database persistence storage.
    /// Returns a standardized <see cref="BaseIdResponse"/> containing the unique tracker identifier of the removed record.
    /// </summary>
    public record DeleteUserCommand(Guid Id) : IRequest<BaseIdResponse>;
}

