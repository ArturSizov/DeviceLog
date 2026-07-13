using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Features.Queries.User;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Application.Mappers;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.AppUser;
using DeviceLog.Contracts.DTO.User;
using DeviceLog.Contracts.Errors;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.User
{
    /// <summary>
    /// Query handler responsible for processing the business workflow to retrieve a single user profile cross-referenced by its identity auth ID.
    /// Implements the MediatR <see cref="IRequestHandler{TRequest, TResponse}"/> contract for clean CQRS read separation.
    /// </summary>
    public class GetByAppUserIdQueryHandler : IRequestHandler<GetByAppUserIdQuery, BaseResponse<UserProfileResponse>>
    {
        private readonly IIdentityService _identityService;
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetByAppUserIdQueryHandler"/> class.
        /// </summary>
        /// <param name="unitOfWork">The centralized operational abstraction managing database repositories access.</param>
        public GetByAppUserIdQueryHandler(IIdentityService identityService, IUnitOfWork unitOfWork)
        {
            _identityService = identityService;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Handles the incoming query request packet.
        /// Fetches the target domain user profile model using the authentication token tracking mapping token and converts it to a DTO.
        /// </summary>
        /// <param name="request">The incoming query contract request message instance containing the core identity system Guid.</param>
        /// <param name="ct">A token to monitor for execution cancellation requests.</param>
        /// <returns>A standardized <see cref="BaseResponse{T}"/> wrapping the loaded <see cref="UserDto"/> record payload if located.</returns>
        public async Task<BaseResponse<UserProfileResponse>> Handle(GetByAppUserIdQuery request, CancellationToken ct)
        {
            var user = await _unitOfWork.UsersRepository.GetByAppUserIdAsync(request.AppUserId, ct);

            if (user == null)
                return BaseResponse<UserProfileResponse>.ValidationError("AppUserId", ErrorCodes.UserNotFound, "User not found");

            var email = await _identityService.GetEmailByAppUserIdAsync(user.AppUserId);

            var devices = await _unitOfWork.DevicesRepository.GetByUserIdAsync(request.AppUserId, ct);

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
