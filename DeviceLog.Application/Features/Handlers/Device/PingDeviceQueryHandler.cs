using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Features.Queries.Device;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Errors;
using MediatR;
using System.Net;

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
            if (!IPAddress.TryParse(request.Ip, out var address))
                return BaseResponse<DevicePingResponse>.ValidationError("Ip", ErrorCodes.InvalidIpAddress, "Invalid IP address format");

            if (IsPrivateOrReserved(address))
                return BaseResponse<DevicePingResponse>.ValidationError("Ip", ErrorCodes.InvalidIpAddress, "Pinging private or reserved IP addresses is not allowed");

            var (isAvailable, latency) = await _pingService.PingWithLatencyAsync(request.Ip, ct);

            return BaseResponse<DevicePingResponse>.Success(new DevicePingResponse
            {
                Ip = request.Ip,
                IsAvailable = isAvailable,
                LatencyMs = latency
            });
        }

        private static bool IsPrivateOrReserved(IPAddress address)
        {
            if (IPAddress.IsLoopback(address))
                return true;

            if (address.IsIPv6LinkLocal || address.IsIPv6Multicast || address.IsIPv6SiteLocal)
                return true;

            var bytes = address.GetAddressBytes();

            if (address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
            {
                return bytes[0] == 0 ||
                       bytes[0] == 10 ||
                       bytes[0] == 127 ||
                       bytes[0] == 169 && bytes[1] == 254 ||
                       bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31 ||
                       bytes[0] == 192 && bytes[1] == 168 ||
                       bytes[0] == 192 && bytes[1] == 0 && bytes[2] == 0 ||
                       bytes[0] == 192 && bytes[1] == 0 && bytes[2] == 2 ||
                       bytes[0] >= 224;
            }

            if (address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
            {
                return bytes[0] == 0xFF;
            }

            return false;
        }
    }
}
