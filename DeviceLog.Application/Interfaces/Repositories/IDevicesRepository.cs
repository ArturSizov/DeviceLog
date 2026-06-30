using DeviceLog.Domain.Models;

namespace DeviceLog.Application.Interfaces.Repositories
{
    /// <summary>
    /// Defines the repository contract specifically for managing network devices (<see cref="DeviceModel"/>).
    /// Inherits basic CRUD operations and provides specialized network-based query capabilities.
    /// </summary>
    public interface IDevicesRepository : IBasicCRUD<DeviceModel, Guid>
    {
        /// <summary>
        /// Retrieves a network device by its unique IP address.
        /// Useful for network log mapping, status updates, or preventing duplicate IP allocations.
        /// </summary>
        /// <param name="ip">The IP address of the device to search for.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. 
        /// The task result contains the <see cref="DeviceModel"/> if found; otherwise, <see langword="null"/>.
        /// </returns>
        Task<DeviceModel?> GetDeviceByIpAsync(string ip);
    }
}
