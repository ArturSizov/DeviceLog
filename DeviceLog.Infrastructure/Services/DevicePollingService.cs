using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Infrastructure.HealthChecks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DeviceLog.Infrastructure.Services
{
    /// <summary>
    /// Background service that periodically pings monitored devices and updates their online status.
    /// </summary>
    public class DevicePollingService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<DevicePollingService> _logger;
        private readonly TimeSpan _pollingInterval = TimeSpan.FromSeconds(30);

        public DevicePollingService(IServiceScopeFactory scopeFactory, ILogger<DevicePollingService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        /// <inheritdoc/>
        protected override async Task ExecuteAsync(CancellationToken ct)
        {
            _logger.LogInformation("Device polling service started");

            await Task.Delay(TimeSpan.FromSeconds(10), ct);

            await PollDevicesAsync(ct);

            using var timer = new PeriodicTimer(_pollingInterval);

            while (await timer.WaitForNextTickAsync(ct))
            {
                try
                {
                    await PollDevicesAsync(ct);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unhandled error during device polling cycle");
                }
            }

            _logger.LogInformation("Device polling service stopped");
        }

        private async Task PollDevicesAsync(CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var pingService = scope.ServiceProvider.GetRequiredService<IPingService>();

            var devices = (await unitOfWork.DevicesRepository.GetMonitoredDevicesWithUserAsync(ct)).ToList();

            _logger.LogDebug("Polling {Count} monitored devices", devices.Count);

            foreach (var device in devices)
            {
                var interval = device.User?.PollingIntervalSeconds ?? 30;

                if (device.LastSeen.HasValue &&
                    DateTimeOffset.UtcNow - device.LastSeen.Value < TimeSpan.FromSeconds(interval))
                    continue;

                var isOnline = await pingService.PingAsync(device.Ip, ct: ct);
                await unitOfWork.DevicesRepository.UpdateStatusAsync(device.Id, isOnline, ct);

                if (isOnline)
                    _logger.LogDebug("Device {Ip} is online", device.Ip);
                else
                    _logger.LogWarning("Device {Ip} is offline", device.Ip);

                DevicePollingHealthCheck.MarkSuccess();
            }
        }
    }
}