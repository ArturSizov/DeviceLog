using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.Device;
using MediatR;

namespace DeviceLog.Application.Features.Queries.AppUser
{
    // Application/Features/Queries/Device/GetUserDevicesQuery.cs
    /// <summary>
    /// Query to retrieve all devices belonging to a specific user. Admin only.
    /// </summary>
    /// <param name="UserId">Target user ID.</param>
    public record GetUserDevicesQuery(Guid UserId) : IRequest<BaseResponse<IEnumerable<DeviceResponse>>>;
}
