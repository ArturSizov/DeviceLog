using DeviceLog.Contracts.Contracts.Response;
using MediatR;
namespace DeviceLog.Application.Features.Commands.AppUser
{

    /// <summary>
    /// Command to update an existing app user's profile information.
    /// </summary>
    public record UpdateAppUserCommand(Guid Id, string Name, Guid AppUserId, bool IsDeleted) : IRequest<BaseIdResponse>;
}
