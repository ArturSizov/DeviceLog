using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DeviceLog.Infrastructure.HealthChecks
{
    public class DevicePollingHealthCheck : IHealthCheck
    {
        private static DateTime? _lastSuccessfulPoll;

        public static void MarkSuccess() => _lastSuccessfulPoll = DateTime.UtcNow;

        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken ct)
        {
            if (_lastSuccessfulPoll == null)
                return Task.FromResult(HealthCheckResult.Unhealthy("Polling has never run"));

            var timeSinceLastPoll = DateTime.UtcNow - _lastSuccessfulPoll.Value;

            return Task.FromResult(timeSinceLastPoll.TotalMinutes > 5
                ? HealthCheckResult.Unhealthy($"Last successful poll: {_lastSuccessfulPoll.Value}")
                : HealthCheckResult.Healthy($"Last successful poll: {_lastSuccessfulPoll.Value}"));
        }
    }
}
