using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Features.Queries.AppUser;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.AppUser;
using DeviceLog.Contracts.Contracts.Response.Device;
using DeviceLog.Domain.Models;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.AppUser
{

    /// Handles retrieval of all registered users for the admin panel.
    /// </summary>
    public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, BaseResponse<IEnumerable<UserProfileResponse>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IIdentityService _identityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUsersQueryHandler"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for domain data access.</param>
        /// <param name="identityService">Identity service for email retrieval.</param>
        public GetUsersQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
        {
            _unitOfWork = unitOfWork;
            _identityService = identityService;
        }

        /// <summary>
        /// Retrieves all users with their device count and account status.
        /// </summary>
        /// <param name="request">Empty query.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Collection of user profiles.</returns>
        public async Task<BaseResponse<IEnumerable<UserProfileResponse>>> Handle(GetUsersQuery request, CancellationToken ct)
        {
            var users = await _unitOfWork.UsersRepository.ReadAllAsync(ct);
            var result = new List<UserProfileResponse>();

            foreach (var user in users)
            {
                var email = await _identityService.GetEmailByAppUserIdAsync(user.AppUserId);
                var devices = await _unitOfWork.DevicesRepository.GetByUserIdAsync(user.Id, ct);

                result.Add(new UserProfileResponse
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = email.Data ?? string.Empty,
                    DeviceCount = devices.Count(),
                    CreatedAt = DateTimeOffset.UtcNow,
                    IsBlocked = user.IsDeleted
                });
            }

            return BaseResponse<IEnumerable<UserProfileResponse>>.Success(result);
        }
    }
}