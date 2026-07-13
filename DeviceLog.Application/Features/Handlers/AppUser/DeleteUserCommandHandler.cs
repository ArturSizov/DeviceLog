using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Features.Commands.AppUser;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Errors;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.AppUser
{
    /// <summary>
    /// Handles user account deletion by delegating to the identity service.
    /// </summary>
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, BaseIdResponse>
    {
        private readonly IIdentityService _identityService;
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserCommandHandler"/> class.
        /// </summary>
        /// <param name="identityService">Identity service for account deletion operations.</param>
        /// /// <param name="unitOfWork">Identity unit of work.</param>
        public DeleteUserCommandHandler(IIdentityService identityService, IUnitOfWork unitOfWork)
        {
            _identityService = identityService;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Deletes the user account matching the provided identifier.
        /// </summary>
        /// <param name="request">Delete command containing the target user ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Deleted user ID on success; validation error if user not found.</returns>
        public async Task<BaseIdResponse> Handle(DeleteUserCommand request, CancellationToken ct)
        {
            var userEntiry = await _unitOfWork.UsersRepository.GetByIdAsync(request.UserId, ct);

            if(userEntiry == null)
                if (userEntiry == null)
                    return BaseIdResponse.ValidationError("UserId", ErrorCodes.UserNotFound, "User not found");

            return await _identityService.DeleteAccountAsync(userEntiry.AppUserId);
        }
    }
}