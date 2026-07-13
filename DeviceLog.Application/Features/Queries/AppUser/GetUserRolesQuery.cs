using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Queries.AppUser
{
    /// <summary>
    /// Query to retrieve all security roles assigned to a specific user.
    /// </summary>
    /// <param name="UserId">Unique identifier of the target user.</param>
    public record GetUserRolesQuery(Guid UserId) : IRequest<BaseResponse<IList<string>>>;
}
