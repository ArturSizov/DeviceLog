using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.User
{
    /// <summary>
    /// Command contract for flagging an active user profile as soft-deleted (archived) without immediate physical asset purging.
    /// Returns a standardized <see cref="BaseIdResponse"/> wrapping the identifier of the archived account.
    /// </summary>
    /// <param name="Id">The unique identifier (GUID) of the target user record to be flagged for soft deletion.</param>
    public record SoftDeleteCommand(Guid Id) : IRequest<BaseIdResponse>;
}

