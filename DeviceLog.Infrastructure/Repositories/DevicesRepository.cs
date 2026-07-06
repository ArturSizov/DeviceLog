using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Application.Mapping;
using DeviceLog.Domain.Models;
using DeviceLog.Infrastructure.Identity.Supply;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DeviceLog.Infrastructure.Repositories
{
    public class DevicesRepository : IDevicesRepository
    {
        /// <summary>
        /// Logger 
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// Db context
        /// </summary>
        private readonly DeviceLogDbContext _dbContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="DevicesRepository"/> class.
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="dbContext"></param>
        public DevicesRepository(ILogger<DevicesRepository> logger, DeviceLogDbContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }

        /// <inheritdoc/>
        public async Task<DeviceModel?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching device entity from database by ID: {Id}", id);

            var entity = await _dbContext.DevicesEntity
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id, ct);

            return entity?.ToModel();
        }

        /// <inheritdoc/>
        public async Task<DeviceModel?> GetDeviceByIpAsync(string ip, CancellationToken ct = default)
        {
            _logger.LogInformation("Querying database for device asset matching IP address: {Ip}", ip);

            var entity = await _dbContext.DevicesEntity
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Ip == ip, ct);

            return entity?.ToModel();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<DeviceModel>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        {
            _logger.LogInformation("Extracting device collection for authorized User ID: {UserId}", userId);

            var entities = await _dbContext.DevicesEntity
                .AsNoTracking()
                .Where(d => d.UserId == userId)
                .ToListAsync(ct);

            return entities.Select(e => e.ToModel());
        }

        /// <inheritdoc/>
        public async Task<Guid> CreateAsync(string name, string ip, Guid userId, bool isMonitoringEnabled = true, CancellationToken ct = default)
        {
            _logger.LogInformation("Creating a new device database entity for User: {UserId}", userId);

            var entity = new DeviceEntity
            {
                Id = Guid.NewGuid(),
                Name = name,
                Ip = ip,
                UserId = userId,
                IsMonitoringEnabled = isMonitoringEnabled,
            };

            await _dbContext.DevicesEntity.AddAsync(entity, ct);

            return entity.Id;
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            _logger.LogInformation("Executing remote database atomic removal sequence for tracking ID: {Id}", id);

            await _dbContext.DevicesEntity
                .Where(d => d.Id == id)
                .ExecuteDeleteAsync(ct);
        }

        /// <inheritdoc/>
        public async Task<bool> UpdateFieldsAsync(Guid id, string name, string ip, Guid userId, string? location, bool isMonitoringEnabled, CancellationToken ct = default)
        {
            _logger.LogInformation("Executing remote database atomic update sequence for device properties: {Id}", id);

            var rowsAffected = await _dbContext.DevicesEntity
                .Where(d => d.Id == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(b => b.Name, name)
                    .SetProperty(b => b.Ip, ip)
                    .SetProperty(b => b.UserId, userId)
                    .SetProperty(b => b.Location, location)
                    .SetProperty(b => b.IsMonitoringEnabled, isMonitoringEnabled),
                    ct);
            return rowsAffected > 0;
        }

        /// <inheritdoc/>
        public async Task<bool> UpdateStatusAsync(Guid id, bool isOnline, CancellationToken ct = default)
        {
            _logger.LogInformation("Executing remote database atomic update for device connectivity status: {Id} -> IsOnline: {Status}", id, isOnline);

            var rowsAffected = await _dbContext.DevicesEntity
                .Where(d => d.Id == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(b => b.IsOnline, isOnline),
                    ct);

            _logger.LogInformation("Database connectivity status update sequence finished for device: {Id}. Success: {IsSuccess}", id, rowsAffected > 0);

            return rowsAffected > 0;
        }
    }
}
