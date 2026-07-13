using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Features.Queries.User;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.AppUser;
using DeviceLog.Contracts.Errors;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.User
{
    /// <summary>
    /// Handles user profile retrieval by delegating to the identity service and user repository.
    /// </summary>
    public class GetUserProfileQueryHandler : IRequestHandler<GetUserProfileQuery, BaseResponse<UserProfileResponse>>
    {
        private readonly IIdentityService _identityService;
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUserProfileQueryHandler"/> class.
        /// </summary>
        /// <param name="identityService">Identity service for user lookup.</param>
        /// <param name="unitOfWork">Unit of work for domain profile and device queries.</param>
        public GetUserProfileQueryHandler(IIdentityService identityService, IUnitOfWork unitOfWork)
        {
            _identityService = identityService;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Retrieves the profile for the specified user.
        /// </summary>
        /// <param name="request">Query containing the target user ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>User profile with device count on success; validation error if user not found.</returns>
        public async Task<BaseResponse<UserProfileResponse>> Handle(GetUserProfileQuery request, CancellationToken ct)
        {
            var user = await _unitOfWork.UsersRepository.GetByIdAsync(request.UserId, ct);
 
            if (user == null)
                return BaseResponse<UserProfileResponse>.ValidationError("UserId", ErrorCodes.UserNotFound, "User not found");

            var email = await _identityService.GetEmailByAppUserIdAsync(user.AppUserId);

            var devices = await _unitOfWork.DevicesRepository.GetByUserIdAsync(request.UserId, ct);

            return BaseResponse<UserProfileResponse>.Success(new UserProfileResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = email.Data ?? string.Empty,
                DeviceCount = devices.Count(),
                CreatedAt = DateTimeOffset.UtcNow
            });
        }
    }
}