using DeviceLog.Contracts.DTO.Device;
using DeviceLog.Domain.Models;

namespace DeviceLog.Application.Mappers;

/// <summary>
/// Provides high-performance extension methods for bidirectional mapping between <see cref="DeviceDto"/> and <see cref="DeviceModel"/>.
/// </summary>
public static class DeviceMapperDto
{
    /// <summary>
    /// Maps a <see cref="DeviceDto"/> (Data Transfer Object) received from the API to a core <see cref="DeviceModel"/> domain entity.
    /// </summary>
    /// <param name="dto">The source data transfer object containing incoming device parameters.</param>
    /// <returns>A new, independent instance of <see cref="DeviceModel"/> populated with the DTO values.</returns>
    public static DeviceModel ToModel(this DeviceDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        Ip = dto.Ip,
        Location = dto.Location,
        UserId = dto.UserId,
        IsOnline = dto.IsOnline,
        IsMonitoringEnabled = dto.IsMonitoringEnabled
    };

    /// <summary>
    /// Maps a internal <see cref="DeviceModel"/> domain entity to a safe <see cref="DeviceDto"/> for API responses.
    /// </summary>
    /// <param name="model">The source device domain model fetched from the database or business logic.</param>
    /// <returns>A new instance of <see cref="DeviceDto"/> formatted for network transmission.</returns>
    public static DeviceDto ToDto(this DeviceModel model) => new()
    {
        Id = model.Id,
        Name = model.Name,
        Location = model.Location,
        Ip = model.Ip,
        UserId = model.UserId,
        IsOnline = model.IsOnline,
        IsMonitoringEnabled = model.IsMonitoringEnabled
    };
}
