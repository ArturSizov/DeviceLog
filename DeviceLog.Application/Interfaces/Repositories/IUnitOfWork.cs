namespace DeviceLog.Application.Interfaces.Repositories
{
    /// <summary>
    /// Defines the contract for the Unit of Work pattern.
    /// Coordinates the work of multiple repositories and ensures atomic transactions.
    /// </summary>
    public interface IUnitOfWork
    {
        /// <summary>
        /// Gets the repository responsible for managing user accounts and profiles.
        /// </summary>
        public IUsersRepository UsersRepository { get; }

        /// <summary>
        /// Gets the repository responsible for managing network devices.
        /// </summary>
        public IDevicesRepository DevicesRepository { get; }

        /// <summary>
        /// Persists all pending tracking changes made within the current business transaction to the database.
        /// </summary>
        /// <param name="cancellation">A token to monitor for cancellation requests.</param>
        /// <returns>
        /// A task that represents the asynchronous save operation. 
        /// The task result contains <see langword="true"/> if changes were successfully saved; 
        /// otherwise, <see langword="false"/> (e.g., if no state modifications were detected).
        /// </returns>
        Task<bool> CompleteAsync(CancellationToken cancellation = default);
    }
}
