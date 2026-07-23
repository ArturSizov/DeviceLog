using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Features.Queries.AppUser;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Application.Mappers;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.AppUser;
using DeviceLog.Contracts.Contracts.Response.Device;
using DeviceLog.Domain.Models;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.AppUser
{

    /// Handles retrieval of all registered users for the admin panel.
    /// </summary>
    public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, BaseResponse<PaginatedUsersResponse>>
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
        public async Task<BaseResponse<PaginatedUsersResponse>> Handle(GetUsersQuery request, CancellationToken ct)
        {
            var (users, totalCount) = await _unitOfWork.UsersRepository.GetUsersPaginatedAsync(request.Page, request.PageSize, ct);

            var emails = await _identityService.GetEmailsByAppUserIdsBatchAsync(users.Select(u => u.AppUserId), ct);

            var result = users.Select(u => new UserProfileResponse
            {
                Id = u.Id,
                Name = u.Name,
                Email = emails.GetValueOrDefault(u.AppUserId, string.Empty),
                DeviceCount = u.DeviceCount,
                CreatedAt = u.CreatedAt,
                IsBlocked = u.IsDeleted
            });

            var response = new PaginatedUsersResponse
            {
                Items = result,
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize
            };

            return BaseResponse<PaginatedUsersResponse>.Success(response);
        }
    }
}