using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.AppUser;
using MediatR;

namespace DeviceLog.Application.Features.Queries.User
{
    /// <summary>
    /// Query contract for cross-referencing and retrieving a business user profile based on its core identity authentication subsystem token mapping.
    /// Returns a standardized <see cref="BaseResponse{T}"/> wrapping the matching profile payload.
    /// </summary>
    /// <param name="AppUserId">The unique authentication identifier tracking token (AppUserId Guid) used for searching.</param>
    public record GetByAppUserIdQuery(Guid AppUserId) : IRequest<BaseResponse<UserProfileResponse>>;
}
