using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Features.Queries.AppUser;
using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.AppUser
{
    /// <summary>
    /// Handles user roles retrieval by delegating to the identity service.
    /// </summary>
    public class GetUserRolesQueryHandler : IRequestHandler<GetUserRolesQuery, BaseResponse<IList<string>>>
    {
        private readonly IIdentityService _identityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUserRolesQueryHandler"/> class.
        /// </summary>
        /// <param name="identityService">Identity service for role retrieval operations.</param>
        public GetUserRolesQueryHandler(IIdentityService identityService)
            => _identityService = identityService;

        /// <summary>
        /// Retrieves all roles assigned to the specified user.
        /// </summary>
        /// <param name="request">Query containing the target user ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>List of role names on success; validation error if user not found.</returns>
        public async Task<BaseResponse<IList<string>>> Handle(GetUserRolesQuery request, CancellationToken ct)
            => await _identityService.GetUserRolesAsync(request.UserId);
    }
}