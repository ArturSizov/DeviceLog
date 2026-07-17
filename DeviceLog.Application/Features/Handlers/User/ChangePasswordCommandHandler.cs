using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Features.Commands.User;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Errors;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.User
{
    /// <summary>
    /// Handles password change by delegating to the identity service.
    /// </summary>
    public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, BaseIdResponse>
    {
        private readonly IIdentityService _identityService;
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangePasswordCommandHandler"/> class.
        /// </summary>
        /// <param name="identityService">Identity service for password management operations.</param>
        public ChangePasswordCommandHandler(IIdentityService identityService, IUnitOfWork unitOfWork)
        {
            _identityService = identityService;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Changes the user's password after verifying the current one.
        /// </summary>
        /// <param name="request">Change password command with current and new passwords.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>User ID on success; validation error if current password is incorrect.</returns>
        public async Task<BaseIdResponse> Handle(ChangePasswordCommand request, CancellationToken ct)
        {
            var userEntity = await _unitOfWork.UsersRepository.GetByAppUserIdAsync(request.UserId, ct);

            if (userEntity == null)
                return BaseIdResponse.ValidationError("UserId", ErrorCodes.UserNotFound, "User not found");

            return await _identityService.ChangePasswordAsync(userEntity.AppUserId, request.CurrentPassword, request.NewPassword);
        }
    }
}