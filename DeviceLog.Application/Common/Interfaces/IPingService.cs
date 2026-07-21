namespace DeviceLog.Application.Common.Interfaces
{
    /// <summary>
    /// Contract for network device ping operations.
    /// </summary>
    public interface IPingService
    {
        /// <summary>
        /// Pings a device and returns its reachability status.
        /// </summary>
        /// <param name="ip">Device IP address.</param>
        /// <param name="timeoutMs">Timeout in milliseconds. Default 1000.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if device responded to ping.</returns>
        Task<bool> PingAsync(string ip, int timeoutMs = 1000, CancellationToken ct = default);

        /// <summary>
        /// Pings a device by its IP address and returns both availability and round-trip latency.
        /// Used for diagnostic checks before device registration or for ad-hoc network troubleshooting.
        /// </summary>
        /// <param name="ip">Device IP address (IPv4 or IPv6).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// A tuple containing:
        /// <list type="bullet">
        /// <item><description><c>IsAvailable</c> — <see langword="true"/> if the device responded to the ping within the timeout.</description></item>
        /// <item><description><c>LatencyMs</c> — Round-trip time in milliseconds, or <see langword="null"/> if the device is unreachable.</description></item>
        /// </list>
        /// </returns>
        Task<(bool IsAvailable, long? LatencyMs)> PingWithLatencyAsync(string ip, CancellationToken ct = default);
    }
}
