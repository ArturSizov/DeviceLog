using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.User
{
    /// <summary>
    /// Command to update the current authenticated user's profile name.
    /// </summary>
    /// <param name="Id">Domain user GUID from the JWT token.</param>
    /// <param name="Name">Updated display name.</param>
    public record UpdateMyProfileCommand(Guid Id, string Name) : IRequest<BaseIdResponse>;
}
