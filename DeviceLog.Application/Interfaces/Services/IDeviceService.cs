using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.DTO.Device;

namespace DeviceLog.Application.Interfaces.Services
{
    /// <summary>
    /// Defines the business logic contract for managing network devices.
    /// Acts as an intermediary layer between API controllers and the data access layer.
    /// </summary>
    public interface IDeviceService
    {
        /// <summary>
        /// Registers and creates a new network device in the system.
        /// </summary>
        /// <param name="dto">The data transfer object containing initial device configuration.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A standardized response containing the unique identifier of the newly created device.</returns>
        Task<BaseIdResponse> CreateAsync(CreateDeviceDto dto, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves a list of all network devices.
        /// </summary>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A standardized response containing a collection of device details.</returns>
        Task<BaseResponse<IEnumerable<DeviceDto>>> ReadAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves the details of a specific network device by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier (GUID) of the device.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A standardized response containing the device data.</returns>
        Task<BaseResponse<DeviceDto>> ReadAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates the configuration or properties of an existing network device.
        /// </summary>
        /// <param name="device">The data transfer object containing updated device details.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A standardized response containing the updated device data.</returns>
        Task<BaseResponse<DeviceDto>> UpdateAsync(DeviceDto device, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes a network device from the system by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier (GUID) of the device to be deleted.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A standardized response confirming the deletion along with the identifier of the removed device.</returns>
        Task<BaseIdResponse> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Finds and retrieves a specific network device by its unique IP address.
        /// </summary>
        /// <param name="ip">The IP address of the device to search for.</param>
        /// <returns>A standardized response containing the device data if found.</returns>
        Task<BaseResponse<DeviceDto>> GetDeviceByIpAsync(string ip);
    }
}
