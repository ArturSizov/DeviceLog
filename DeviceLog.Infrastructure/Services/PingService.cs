using DeviceLog.Application.Common.Interfaces;
using System.Net;
using System.Net.NetworkInformation;

namespace DeviceLog.Infrastructure.Services
{
    /// <summary>
    /// Performs ICMP ping checks against device IP addresses.
    /// </summary>
    public class PingService : IPingService
    {
        /// <inheritdoc/>
        public async Task<bool> PingAsync(string ip, int timeoutMs = 1000, CancellationToken ct = default)
        {
            try
            {
                using var ping = new Ping();
                var reply = await ping.SendPingAsync(IPAddress.Parse(ip), timeout: TimeSpan.FromMilliseconds(timeoutMs), cancellationToken: ct);
                return reply.Status == IPStatus.Success;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                return false;
            }
        }

        /// <inheritdoc/>
        public async Task<(bool IsAvailable, long? LatencyMs)> PingWithLatencyAsync(string ip, CancellationToken ct = default)
        {
            try
            {
                using var ping = new Ping();
                var reply = await ping.SendPingAsync(IPAddress.Parse(ip), timeout: TimeSpan.FromMilliseconds(1000), cancellationToken: ct);

                return (reply.Status == IPStatus.Success, reply.Status == IPStatus.Success ? reply.RoundtripTime : null);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                return (false, null);
            }
        }
    }
}