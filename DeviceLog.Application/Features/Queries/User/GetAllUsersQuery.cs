using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.DTO.User;
using MediatR;

namespace DeviceLog.Application.Features.Queries.User
{
    /// <summary>
    /// Query contract for scanning system persistence tables to compile a complete list registry of all active user records.
    /// Follows the CQRS read-only pipeline architecture and returns a standardized, typed payload envelope.
    /// </summary>
    public record GetAllUsersQuery() : IRequest<BaseResponse<IEnumerable<UserDto>>>;
}
