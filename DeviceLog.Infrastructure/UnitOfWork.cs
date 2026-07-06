using DeviceLog.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeviceLog.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        /// <summary>
        /// Data context
        /// </summary>
        private readonly DeviceLogDbContext _dataContext;

        /// <inheritdoc/>
        public IDevicesRepository DevicesRepository { get; }

        /// <inheritdoc/>
        public IUsersRepository UsersRepository { get; }

        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="dataContext"></param>
        /// <param name="itemsRepository"></param>
        public UnitOfWork(DeviceLogDbContext dataContext, IDevicesRepository devicesRepository, IUsersRepository usersRepository)
        {
            _dataContext = dataContext;
            DevicesRepository = devicesRepository;
            UsersRepository  = usersRepository;
        }

        /// <inheritdoc/>
        public async Task<bool> CompleteAsync(CancellationToken cancellation = default)
        {
            if (!_dataContext.ChangeTracker.HasChanges())
                return true;

            return await _dataContext.SaveChangesAsync(cancellation) > 0;
        }
    }
}