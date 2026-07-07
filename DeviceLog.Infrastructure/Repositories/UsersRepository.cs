using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Application.Mapping;
using DeviceLog.Domain.Models;
using DeviceLog.Infrastructure.Identity.Supply;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DeviceLog.Infrastructure.Repositories
{
    public class UsersRepository : IUsersRepository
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
        public UsersRepository(ILogger<UsersRepository> logger, DeviceLogDbContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }

        /// <inheritdoc/>
        public async Task<Guid> CreateAsync(string name, Guid appUserId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Initiating database insertion sequence for a new User profile entity record: {Name}", name);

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
            _logger.LogInformation("Executing remote database atomic removal sequence for tracking ID: {Id}", id);

            await _dbContext.UsersEntity
                .Where(d => d.Id == id)
                .ExecuteDeleteAsync(ct);
        }

        /// <inheritdoc/>
        public async Task<UserModel?> GetByAppUserIdAsync(Guid appUserId, CancellationToken ct = default)
        {
            try
            {
                _logger.LogInformation("Scanning database schema for user record linked to Identity User ID: {AppUserId}", appUserId);

                var foundEntity = await _dbContext.UsersEntity
                    .AsNoTracking()
                    .FirstOrDefaultAsync(user => user.AppUserId == appUserId, ct);

                if (foundEntity == null)
                {
                    _logger.LogInformation("No single user record matches the requested authorization identity app user ID credentials: {AppUserId}", appUserId);
                    return null;
                }

                return foundEntity.ToModel();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Critical database layer disruption encountered while reading user by app user ID identity: {AppUserId}", appUserId);
                throw;
            }
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<UserModel>> ReadAllAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Initiating database schema scan to compile global users registry report.");

            var entities = await _dbContext.UsersEntity
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var userModelsList = entities.Select(entity => entity.ToModel());

            _logger.LogInformation("Global database scan finalized successfully. Total users loaded into context: {Count}", entities.Count);

            return userModelsList;
        }

        /// <inheritdoc/>
        public async Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default)
        {
            _logger.LogInformation("Attempt to soft-delete the user profile: {Id}", id);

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
            _logger.LogInformation("Fetching user entity from database by ID: {Id}", id);

            var entity = await _dbContext.UsersEntity
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id, ct);

            return entity?.ToModel();
        }

        /// <inheritdoc/>
        public async Task<bool> UpdateFieldsAsync(Guid id, string name, Guid appUserId, bool isDeleted, CancellationToken ct = default)
        {
            _logger.LogInformation("Executing remote database atomic update sequence for user properties: {Id}", id);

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
        public async Task<bool> ExistsAsync(Guid userId, CancellationToken ct = default)
            => await _dbContext.UsersEntity
                .AnyAsync(u => u.Id == userId, ct);
    }
}
