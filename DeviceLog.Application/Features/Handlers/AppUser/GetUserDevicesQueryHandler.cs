using DeviceLog.Application.Features.Queries.AppUser;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.Device;
using DeviceLog.Contracts.Errors;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.AppUser
{ 
    /// <summary>
    /// Handles retrieval of devices belonging to a specific user for the admin panel.
    /// </summary>
    public class GetUserDevicesQueryHandler : IRequestHandler<GetUserDevicesQuery, BaseResponse<IEnumerable<DeviceResponse>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUserDevicesQueryHandler"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for domain data access.</param>
        public GetUserDevicesQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        /// <summary>
        /// Retrieves all devices owned by the specified user.
        /// </summary>
        /// <param name="request">Query with target user ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Collection of user's devices; validation error if user not found.</returns>
        public async Task<BaseResponse<IEnumerable<DeviceResponse>>> Handle(GetUserDevicesQuery request, CancellationToken ct)
        {
            var user = await _unitOfWork.UsersRepository.GetByIdAsync(request.UserId, ct);

            if (user == null)
                return BaseResponse<IEnumerable<DeviceResponse>>.ValidationError(
                    "UserId", ErrorCodes.UserNotFound, "User not found");

            var devices = await _unitOfWork.DevicesRepository.GetByUserIdAsync(request.UserId, ct);

            var result = devices.Select(d => new DeviceResponse
            {
                Id = d.Id,
                Name = d.Name,
                Ip = d.Ip,
                Location = d.Location,
                IsOnline = d.IsOnline,
                IsMonitoringEnabled = d.IsMonitoringEnabled,
                UserId = user.Id,
                UserName = user.Name
            });

            return BaseResponse<IEnumerable<DeviceResponse>>.Success(result);
        }
    }
}