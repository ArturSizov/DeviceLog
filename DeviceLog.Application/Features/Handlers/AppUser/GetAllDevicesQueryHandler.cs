using DeviceLog.Application.Features.Queries.AppUser;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.Device;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.AppUser
{
    /// <summary>
    /// Handles retrieval of all devices across all users for the admin panel.
    /// </summary>
    public class GetAllDevicesQueryHandler : IRequestHandler<GetAllDevicesQuery, BaseResponse<IEnumerable<DeviceResponse>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAllDevicesQueryHandler"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for domain data access.</param>
        public GetAllDevicesQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        /// <summary>
        /// Retrieves all devices in the system with owner information.
        /// </summary>
        /// <param name="request">Empty query.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Collection of devices with owner details.</returns>
        public async Task<BaseResponse<IEnumerable<DeviceResponse>>> Handle(GetAllDevicesQuery request, CancellationToken ct)
        {
            var users = await _unitOfWork.UsersRepository.ReadAllAsync(ct);
            var result = new List<DeviceResponse>();

            foreach (var user in users)
            {
                var devices = await _unitOfWork.DevicesRepository.GetByUserIdAsync(user.Id, ct);

                result.AddRange(devices.Select(d => new DeviceResponse
                {
                    Id = d.Id,
                    Name = d.Name,
                    Ip = d.Ip,
                    Location = d.Location,
                    IsOnline = d.IsOnline,
                    IsMonitoringEnabled = d.IsMonitoringEnabled,
                    UserId = user.Id,
                    UserName = user.Name
                }));
            }

            return BaseResponse<IEnumerable<DeviceResponse>>.Success(result);
        }
    }
}