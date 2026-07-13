using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.AppUser;
using MediatR;

namespace DeviceLog.Application.Features.Queries.AppUser
{
    /// <summary>
    /// Query to retrieve all registered users. Admin only.
    /// </summary>
    public record GetAllUsersQuery : IRequest<BaseResponse<IEnumerable<UserProfileResponse>>>;
}
