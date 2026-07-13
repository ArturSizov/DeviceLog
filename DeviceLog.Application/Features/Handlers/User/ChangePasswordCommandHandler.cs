using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Features.Commands.User;
using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.User
{
    /// <summary>
    /// Handles password change by delegating to the identity service.
    /// </summary>
    public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, BaseIdResponse>
    {
        private readonly IIdentityService _identityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangePasswordCommandHandler"/> class.
        /// </summary>
        /// <param name="identityService">Identity service for password management operations.</param>
        public ChangePasswordCommandHandler(IIdentityService identityService)
            => _identityService = identityService;

        /// <summary>
        /// Changes the user's password after verifying the current one.
        /// </summary>
        /// <param name="request">Change password command with current and new passwords.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>User ID on success; validation error if current password is incorrect.</returns>
        public async Task<BaseIdResponse> Handle(ChangePasswordCommand request, CancellationToken ct)
            => await _identityService.ChangePasswordAsync(request.UserId, request.CurrentPassword, request.NewPassword);
    }
}