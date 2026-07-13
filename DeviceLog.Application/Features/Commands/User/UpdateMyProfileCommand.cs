using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.User
{
    /// <summary>
    /// Command to update an existing user's profile information.
    /// </summary>
    public record UpdateMyProfileCommand(Guid Id, string Name) : IRequest<BaseIdResponse>;
}
