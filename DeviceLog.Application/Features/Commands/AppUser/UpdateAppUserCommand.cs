using DeviceLog.Contracts.Contracts.Response;
using MediatR;
namespace DeviceLog.Application.Features.Commands.AppUser
{

    /// <summary>
    /// Command to update a user's profile details. Admin only.
    /// </summary>
    /// <param name="Id">Domain user GUID to update.</param>
    /// <param name="Name">Updated display name.</param>
    /// <param name="AppUserId">Identity user GUID for cross-reference to ASP.NET Core Identity.</param>
    /// <param name="IsDeleted">Soft-delete flag. Set to <see langword="true"/> to archive the profile.</param>
    public record UpdateAppUserCommand(Guid Id, string Name, Guid AppUserId, bool IsDeleted) : IRequest<BaseIdResponse>;
}
