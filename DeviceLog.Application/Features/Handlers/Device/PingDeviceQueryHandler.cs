using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Features.Queries.Device;
using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.Device
{
    /// <summary>
    /// Handles the <see cref="PingDeviceQuery"/> by performing an ICMP ping to the specified IP address.
    /// Returns availability status and round-trip latency without requiring device registration.
    /// </summary>
    /// <param name="request">Query containing the target IP address.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Ping result with availability and latency.</returns>
    public class PingDeviceQueryHandler : IRequestHandler<PingDeviceQuery, BaseResponse<DevicePingResponse>>
    {
        private readonly IPingService _pingService;

        /// <summary>
        /// Initializes a new instance of the <see cref="PingDeviceQueryHandler"/> class.
        /// </summary>
        public PingDeviceQueryHandler(IPingService pingService) => _pingService = pingService;

        /// <summary>
        /// Executes an ICMP ping to the specified IP and returns availability status with latency.
        /// </summary>
        /// <param name="request">Query with target IP address.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Ping result indicating whether the device is reachable and the round-trip time in milliseconds.</returns>
        public async Task<BaseResponse<DevicePingResponse>> Handle(PingDeviceQuery request, CancellationToken ct)
        {
            var (isAvailable, latency) = await _pingService.PingWithLatencyAsync(request.Ip, ct);

            return BaseResponse<DevicePingResponse>.Success(new DevicePingResponse
            {
                Ip = request.Ip,
                IsAvailable = isAvailable,
                LatencyMs = latency
            });
        }
    }
}
