using DeviceLog.Application.Features.Queries.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Application.Mappers;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.DTO.Device;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.Device
{
    /// <summary>
    /// Query handler responsible for processing the business workflow to retrieve a single network device by its IP address.
    /// Implements the MediatR <see cref="IRequestHandler{TRequest, TResponse}"/> contract for clean CQRS read separation.
    /// </summary>
    public class GetDeviceByIpHandler : IRequestHandler<GetDeviceByIpQuery, BaseResponse<DeviceDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDeviceByIpHandler"/> class.
        /// </summary>
        /// <param name="unitOfWork">The centralized operational abstraction managing database repositories access.</param>
        public GetDeviceByIpHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Handles the incoming query packet. 
        /// Fetches pure domain device models from the repository and projects them safely into lightweight data transfer objects.
        /// </summary>
        /// <param name="request">The incoming query contract carrying the target network IP address string.</param>
        /// <param name="ct">A token to monitor for execution cancellation requests.</param>
        /// <returns>A standardized <see cref="BaseResponse{T}"/> wrapping the mapped <see cref="DeviceDto"/> record if found.</returns>
        public async Task<BaseResponse<DeviceDto>> Handle(GetDeviceByIpQuery request, CancellationToken ct)
        {
            var device = await _unitOfWork.DevicesRepository.GetDeviceByIpAsync(request.Ip, ct);

            if (device == null)
                return BaseResponse<DeviceDto>.Failure($"Device with IP address: {request.Ip} not found");

            var deviceDto = device.ToDto();

            return BaseResponse<DeviceDto>.Success(deviceDto);
        }

    }
}