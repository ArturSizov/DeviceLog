using DeviceLog.Contracts.DTO.User;
using DeviceLog.Domain.Models;

namespace DeviceLog.Application.Mappers;

/// <summary>
/// Provides extension methods for bidirectional mapping between <see cref="UserDto"/> and <see cref="UserModel"/>.
/// </summary>
public static class UserMapperDto
{
    /// <summary>
    /// Maps a <see cref="UserDto"/> (Data Transfer Object) to a <see cref="UserModel"/> domain entity.
    /// </summary>
    /// <param name="dto">The source data transfer object containing user information.</param>
    /// <returns>A new instance of <see cref="UserModel"/> with populated fields.</returns>
    public static UserModel ToModel(this UserDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name
    };

    /// <summary>
    /// Maps a <see cref="UserModel"/> domain entity back to a <see cref="UserDto"/> for API responses or data transfer.
    /// </summary>
    /// <param name="model">The source user domain model containing business data.</param>
    /// <returns>A new instance of <see cref="UserDto"/> ready to be sent across layers.</returns>
    public static UserDto ToDto(this UserModel model) => new()
    {
        Id = model.Id,
        Name = model.Name
    };
}
