using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Application.Mapping;
using DeviceLog.Contracts.DTO.Device;
using DeviceLog.Domain.Models;
using DeviceLog.Infrastructure.Identity.Supply;
using Microsoft.EntityFrameworkCore;

namespace DeviceLog.Infrastructure.Repositories
{
    public class DevicesRepository : IDevicesRepository
    {
        /// <summary>
        /// Db context
        /// </summary>
        private readonly DeviceLogDbContext _dbContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="DevicesRepository"/> class.
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="dbContext"></param>
        public DevicesRepository(DeviceLogDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <inheritdoc/>
        public async Task<DeviceModel?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var entity = await _dbContext.DevicesEntity
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id, ct);

            return entity?.ToModel();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<DeviceModel>> GetAllAsync(CancellationToken ct = default)
        {
            var entities = await _dbContext.DevicesEntity
                .AsNoTracking()
                .ToListAsync(ct);

            return entities.Select(entity => entity.ToModel());
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<DeviceModel>> GetAllWithUsersAsync(CancellationToken ct = default)
        {
            var entities = await _dbContext.DevicesEntity
                .AsNoTracking()
                .Include(d => d.User)
                .ToListAsync(ct);

            return entities.Select(entity => entity.ToModel());
        }

        /// <inheritdoc/>
        public async Task<DeviceModel?> GetDeviceByIpAsync(string ip, CancellationToken ct = default)
        {
            var entity = await _dbContext.DevicesEntity
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Ip == ip, ct);

            return entity?.ToModel();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<DeviceModel>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        {
            var entities = await _dbContext.DevicesEntity
                .AsNoTracking()
                .Where(d => d.UserId == userId)
                .ToListAsync(ct);

            return entities.Select(e => e.ToModel());
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<DeviceModel>> GetByAppUserIdAsync(Guid appUserId, CancellationToken ct = default)
        {
            var user = await _dbContext.UsersEntity
               .AsNoTracking()
               .FirstOrDefaultAsync(u => u.AppUserId == appUserId, ct);

            if (user == null)
                return [];

            var entities = await _dbContext.DevicesEntity
                .AsNoTracking()
                .Where(d => d.UserId == user.Id)
                .ToListAsync(ct);

            return entities.Select(e => e.ToModel());
        }

        /// <inheritdoc/>
        public async Task<Guid> CreateAsync(string name, string ip, Guid? userId, string? location, bool isMonitoringEnabled = true, CancellationToken ct = default)
        {
            var entity = new DeviceEntity
            {
                Id = Guid.NewGuid(),
                Name = name,
                Ip = ip,
                UserId = userId,
                Location = location,
                IsMonitoringEnabled = isMonitoringEnabled,
            };

            await _dbContext.DevicesEntity.AddAsync(entity, ct);

            return entity.Id;
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {

            await _dbContext.DevicesEntity
                .Where(d => d.Id == id)
                .ExecuteDeleteAsync(ct);
        }

        /// <inheritdoc/>
        public async Task<bool> UpdateFieldsAsync(Guid id, string name, string ip, Guid? userId, string? location, bool isMonitoringEnabled, CancellationToken ct = default)
        {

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
            var rowsAffected = await _dbContext.DevicesEntity
                    .Where(d => d.Id == id)
                    .ExecuteUpdateAsync(setters => setters
                    .SetProperty(d => d.IsOnline, isOnline)
                    .SetProperty(d => d.LastSeen, DateTimeOffset.UtcNow),
            ct);

            return rowsAffected > 0;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<DeviceModel>> GetMonitoredDevicesAsync(CancellationToken ct = default)
        {
            var entities = await _dbContext.DevicesEntity
                 .AsNoTracking()
                 .Where(d => d.IsMonitoringEnabled)
                 .ToListAsync(ct);

            return entities.Select(e => e.ToModel());
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<DeviceModel>> GetMonitoredDevicesWithUserAsync(CancellationToken ct = default)
        {
            return await _dbContext.DevicesEntity
                .AsNoTracking()
                .Where(d => d.IsMonitoringEnabled)
                .Include(d => d.User)
                .Select(e => e.ToModel())
                .ToListAsync(ct);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<UserWithDevicesCountDto>> GetUsersWithDeviceCountAsync(CancellationToken ct = default)
        {
            return await _dbContext.UsersEntity
                .AsNoTracking()
                .Select(u => new UserWithDevicesCountDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    AppUserId = u.AppUserId,
                    IsDeleted = u.IsDeleted,
                    DeviceCount = u.Devices.Count
                })
                .ToListAsync(ct);
        }

        /// <inheritdoc/>
        public async Task<(IEnumerable<DeviceModel> Devices, int TotalCount)> GetDevicesPaginatedAsync(int page, int pageSize, CancellationToken ct = default)
        {
            var query = _dbContext.DevicesEntity
                .AsNoTracking()
                .OrderBy(d => d.Name)
                .Select(d => new DeviceModel
                {
                    Id = d.Id,
                    Name = d.Name,
                    Ip = d.Ip,
                    IsMonitoringEnabled = d.IsMonitoringEnabled,
                    IsOnline = d.IsOnline,
                    LastSeen = d.LastSeen,
                    Location = d.Location,
                    UserId = d.UserId,
                    User = d.User != null ? d.User.ToModel() : null
                });

            var totalCount = await query.CountAsync(ct);

            var devices = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (devices, totalCount);
        }
    }
}
