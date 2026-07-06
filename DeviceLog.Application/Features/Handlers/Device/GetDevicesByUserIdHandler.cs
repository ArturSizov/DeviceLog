using DeviceLog.Application.Features.Queries.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Application.Mappers;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.DTO.Device;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.Device
{
    /// <summary>
    /// Query handler responsible for processing the business workflow to retrieve all network devices owned by a specific user.
    /// Implements the MediatR <see cref="IRequestHandler{TRequest, TResponse}"/> contract for clean CQRS read separation.
    /// </summary>
    public class GetDevicesByUserIdHandler : IRequestHandler<GetDevicesByUserIdQuery, BaseResponse<IEnumerable<DeviceDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDevicesByUserIdHandler"/> class.
        /// </summary>
        /// <param name="unitOfWork">The centralized operational abstraction managing database repositories access.</param>
        public GetDevicesByUserIdHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Handles the incoming query packet. 
        /// Fetches pure domain device models from the repository and projects them safely into lightweight data transfer objects.
        /// </summary>
        /// <param name="request">The incoming query contract carrying the target owner user identifier tracking Guid.</param>
        /// <param name="ct">A token to monitor for execution cancellation requests.</param>
        /// <returns>A standardized <see cref="BaseResponse{T}"/> wrapping a mapped collection of <see cref="DeviceDto"/> records.</returns>
        public async Task<BaseResponse<IEnumerable<DeviceDto>>> Handle(GetDevicesByUserIdQuery request, CancellationToken ct)
        {
            var devices = await _unitOfWork.DevicesRepository.GetByUserIdAsync(request.UserId, ct);

            var deviceDtos = devices.Select(d => d.ToDto());

            return BaseResponse<IEnumerable<DeviceDto>>.Success(deviceDtos);
        }
    }
}