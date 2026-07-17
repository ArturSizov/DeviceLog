using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.Device;
using MediatR;

namespace DeviceLog.Application.Features.Queries.Device
{
    /// <summary>
    /// Query contract for retrieving a collection of network devices belonging to a specific user.
    /// Follows the CQRS read-only pipeline and returns a standardized, typed <see cref="BaseResponse{T}"/>.
    /// </summary>
    /// <param name="UserId">The unique identifier (GUID) of the owner whose devices are being requested.</param>
    public record GetDevicesByUserIdQuery(Guid UserId) : IRequest<BaseResponse<IEnumerable<DeviceResponse>>>;
}
