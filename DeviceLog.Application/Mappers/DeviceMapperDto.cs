using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Contracts.Response.AppUser;
using DeviceLog.Contracts.Contracts.Response.Device;
using DeviceLog.Domain.Models;

namespace DeviceLog.Application.Mappers;

/// <summary>
/// Provides high-performance extension methods for bidirectional mapping between <see cref="DeviceResponse"/> and <see cref="DeviceModel"/>.
/// </summary>
public static class DeviceMapperDto
{
    /// <summary>
    /// Maps a <see cref="DeviceResponse"/> (Data Transfer Object) received from the API to a core <see cref="DeviceModel"/> domain entity.
    /// </summary>
    /// <param name="response">The source data transfer object containing incoming device parameters.</param>
    /// <returns>A new, independent instance of <see cref="DeviceModel"/> populated with the DTO values.</returns>
    public static DeviceModel ToModel(this DeviceResponse response) => new()
    {
        Id = response.Id,
        Name = response.Name,
        Ip = response.Ip,
        Location = response.Location,
        IsOnline = response.IsOnline,
        IsMonitoringEnabled = response.IsMonitoringEnabled
    };

    /// <summary>
    /// Maps an <see cref="AdminDeviceResponse"/> to a <see cref="DeviceModel"/> domain entity.
    /// Used when converting API responses back to domain models for internal operations.
    /// </summary>
    /// <param name="response">The admin-level device response from the API layer.</param>
    /// <returns>A populated <see cref="DeviceModel"/> instance.</returns>
    public static DeviceModel ToAdminModel(this AdminDeviceResponse response) => new()
    {
        Id = response.Id,
        Name = response.Name,
        Ip = response.Ip,
        Location = response.Location,
        IsOnline = response.IsOnline,
        IsMonitoringEnabled = response.IsMonitoringEnabled,
        UserId = response.UserId
    };

    /// <summary>
    /// Maps a internal <see cref="DeviceModel"/> domain entity to a safe <see cref="DeviceResponse"/> for API responses.
    /// </summary>
    /// <param name="model">The source device domain model fetched from the database or business logic.</param>
    /// <returns>A new instance of <see cref="DeviceResponse"/> formatted for network transmission.</returns>
    public static DeviceResponse ToResponse(this DeviceModel model) => new()
    {
        Id = model.Id,
        Name = model.Name,
        Location = model.Location,
        Ip = model.Ip,
        IsOnline = model.IsOnline,
        IsMonitoringEnabled = model.IsMonitoringEnabled
    };

    /// <summary>
    /// Maps a <see cref="DeviceModel"/> domain entity to an <see cref="AdminDeviceResponse"/>.
    /// Used when preparing admin-level device data for API responses.
    /// </summary>
    /// <param name="model">The domain entity to map from.</param>
    /// <returns>A populated <see cref="AdminDeviceResponse"/> instance.</returns>
    public static AdminDeviceResponse ToAdminResponse(this DeviceModel model) => new()
    {
        Id = model.Id,
        Name = model.Name,
        Location = model.Location,
        Ip = model.Ip,
        IsOnline = model.IsOnline,
        IsMonitoringEnabled = model.IsMonitoringEnabled,
        UserId = model.UserId,
        OwnerName = model?.User?.Name ?? "Unknown"
    };
}
