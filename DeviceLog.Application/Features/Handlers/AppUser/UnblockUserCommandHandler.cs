using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Features.Commands.AppUser;
using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.AppUser
{
    /// <summary>
    /// Handles user account unblocking by delegating to the identity service.
    /// </summary>
    public class UnblockUserCommandHandler : IRequestHandler<UnblockUserCommand, BaseIdResponse>
    {
        private readonly IIdentityService _identityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="UnblockUserCommandHandler"/> class.
        /// </summary>
        /// <param name="identityService">Identity service for account unblocking operations.</param>
        public UnblockUserCommandHandler(IIdentityService identityService)
            => _identityService = identityService;

        /// <summary>
        /// Restores access for the user account matching the provided identifier.
        /// </summary>
        /// <param name="request">Unblock command containing the target user ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Unblocked user ID on success; validation error if user not found.</returns>
        public async Task<BaseIdResponse> Handle(UnblockUserCommand request, CancellationToken ct)
            => await _identityService.UnblockAccountAsync(request.UserId);
    }
}