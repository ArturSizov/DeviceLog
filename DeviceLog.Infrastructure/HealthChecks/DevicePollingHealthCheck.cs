using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Threading;

namespace DeviceLog.Infrastructure.HealthChecks
{
    public class DevicePollingHealthCheck : IHealthCheck
    {
        private static long _lastSuccessfulPollTicks;

        public static void MarkSuccess() => Interlocked.Exchange(ref _lastSuccessfulPollTicks, DateTime.UtcNow.Ticks);

        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken ct)
        {
            var ticks = Interlocked.Read(ref _lastSuccessfulPollTicks);

            if (ticks == 0)
                return Task.FromResult(HealthCheckResult.Unhealthy("Polling has never run"));

            var lastPoll = new DateTime(ticks, DateTimeKind.Utc);
            var timeSinceLastPoll = DateTime.UtcNow - lastPoll;

            return Task.FromResult(timeSinceLastPoll.TotalMinutes > 5
                ? HealthCheckResult.Unhealthy($"Last successful poll: {lastPoll}")
                : HealthCheckResult.Healthy($"Last successful poll: {lastPoll}"));
        }
    }
}
