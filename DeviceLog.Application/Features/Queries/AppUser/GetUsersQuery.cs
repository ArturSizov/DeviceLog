using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.AppUser;
using MediatR;

namespace DeviceLog.Application.Features.Queries.AppUser
{
    /// <summary>
    /// Query to retrieve all registered users. Admin only.
    /// </summary>
    public record GetUsersQuery(int Page = 1, int PageSize = 20) : IRequest<BaseResponse<PaginatedUsersResponse>>;
}
