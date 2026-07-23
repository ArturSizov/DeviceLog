using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Application.Mapping;
using DeviceLog.Contracts.DTO.Device;
using DeviceLog.Domain.Models;
using DeviceLog.Infrastructure.Identity.Supply;
using Microsoft.EntityFrameworkCore;

namespace DeviceLog.Infrastructure.Repositories
{
    public class UsersRepository : IUsersRepository
    {
        private readonly DeviceLogDbContext _dbContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="DevicesRepository"/> class.
        /// </summary>
        /// <param name="dbContext"></param>
        public UsersRepository(DeviceLogDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <inheritdoc/>
        public async Task<Guid> CreateAsync(string name, Guid appUserId, CancellationToken cancellationToken = default)
        {
            var entity = new UserEntity
            {
                Id = Guid.NewGuid(),
                Name = name,
                AppUserId = appUserId
            };

            await _dbContext.UsersEntity.AddAsync(entity, cancellationToken);

            return entity.Id;
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            await _dbContext.UsersEntity
                .Where(d => d.Id == id)
                .ExecuteDeleteAsync(ct);
        }

        /// <inheritdoc/>
        public async Task<UserModel?> GetByAppUserIdAsync(Guid appUserId, CancellationToken ct = default)
        {
            var foundEntity = await _dbContext.UsersEntity
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.AppUserId == appUserId, 
                ct);

            return foundEntity?.ToModel();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<UserModel>> ReadAllAsync(CancellationToken ct = default)
        {
            var entities = await _dbContext.UsersEntity
                .AsNoTracking()
                .ToListAsync(ct);

            return entities.Select(entity => entity.ToModel());
        }

        /// <inheritdoc/>
        public async Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default)
        {
            var rowsAffected = await _dbContext.UsersEntity
                .Where(d => d.Id == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(b => b.IsDeleted, true),
                    ct);

            return rowsAffected > 0;
        }

        /// <inheritdoc/>
        public async Task<UserModel?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var entity = await _dbContext.UsersEntity
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id, ct);

            return entity?.ToModel();
        }

        /// <inheritdoc/>
        public async Task<bool> UpdateFieldsAsync(Guid id, string name, Guid appUserId, bool isDeleted, CancellationToken ct = default)
        {
            var rowsAffected = await _dbContext.UsersEntity
                .Where(d => d.Id == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(b => b.Name, name)
                    .SetProperty(b => b.AppUserId, appUserId)
                    .SetProperty(b => b.IsDeleted, isDeleted),
                    ct);

            return rowsAffected > 0;
        }

        /// <inheritdoc/>
        public async Task<bool> UpdateFieldPollingIntervalAsync(Guid id, int intervalSeconds, CancellationToken ct = default)
        {
            var rowsAffected = await _dbContext.UsersEntity
               .Where(d => d.Id == id)
               .ExecuteUpdateAsync(setters => setters
                   .SetProperty(b => b.PollingIntervalSeconds, intervalSeconds),
                   ct);

            return rowsAffected > 0;
        }

        /// <inheritdoc/>
        public async Task<bool> UpdateOwnProfileAsync(Guid id, string name, CancellationToken ct = default)
        {
            var rowsAffected = await _dbContext.UsersEntity
                .Where(d => d.Id == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(b => b.Name, name),
                    ct);
            return rowsAffected > 0;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsUserAsync(Guid? userId, CancellationToken ct = default)
        {
            return await _dbContext.UsersEntity
                        .AnyAsync(u => u.Id == userId,
                        ct);
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAppUserAsync(Guid appUserId, CancellationToken ct = default)
        {
            return await _dbContext.UsersEntity
                        .AnyAsync(u => u.AppUserId == appUserId,
                        ct);
        }

        /// <inheritdoc/>
        public async Task<(IEnumerable<UserWithDevicesCountDto> Users, int TotalCount)> GetUsersPaginatedAsync(int page, int pageSize, CancellationToken ct = default)
        {
            var query = _dbContext.UsersEntity
                .AsNoTracking()
                .Select(u => new UserWithDevicesCountDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    AppUserId = u.AppUserId,
                    IsDeleted = u.IsDeleted,
                    DeviceCount = u.Devices.Count,
                    CreatedAt = u.CreatedAt
                });

            var totalCount = await query.CountAsync(ct);

            var users = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (users, totalCount);
        }
    }
}
