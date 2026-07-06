using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.DTO.User;
using MediatR;

namespace DeviceLog.Application.Features.Queries.User
{
    /// <summary>
    /// Query contract for retrieving specific individual user account data details from persistent storage by its core profile tracker.
    /// Returns a standardized <see cref="BaseResponse{T}"/> wrapping the loaded data transfer object payload.
    /// </summary>
    /// <param name="Id">The unique profile identifier (GUID) used to locate the user record.</param>
    public record GetByUserIdQuery(Guid Id) : IRequest<BaseResponse<UserDto>>;
}
