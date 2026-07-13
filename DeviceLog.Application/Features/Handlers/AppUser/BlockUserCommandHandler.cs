using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Features.Commands.AppUser;
using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.AppUser
{
    /// <summary>
    /// Handles user account blocking by delegating to the identity service.
    /// </summary>
    public class BlockUserCommandHandler : IRequestHandler<BlockUserCommand, BaseIdResponse>
    {
        private readonly IIdentityService _identityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="BlockUserCommandHandler"/> class.
        /// </summary>
        /// <param name="identityService">Identity service for account blocking operations.</param>
        public BlockUserCommandHandler(IIdentityService identityService)
            => _identityService = identityService;

        /// <summary>
        /// Blocks the user account matching the provided identifier.
        /// </summary>
        /// <param name="request">Block command containing the target user ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Blocked user ID on success; validation error if user not found.</returns>
        public async Task<BaseIdResponse> Handle(BlockUserCommand request, CancellationToken ct)
            => await _identityService.BlockAccountAsync(request.UserId);
    }
}