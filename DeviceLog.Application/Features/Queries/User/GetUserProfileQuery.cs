using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.AppUser;
using MediatR;

namespace DeviceLog.Application.Features.Queries.User
{
    /// <summary>
    /// Query to retrieve the profile of a specific user.
    /// </summary>
    /// <param name="UserId">Unique identifier of the target user.</param>
    public record GetUserProfileQuery(Guid UserId) : IRequest<BaseResponse<UserProfileResponse>>;
}