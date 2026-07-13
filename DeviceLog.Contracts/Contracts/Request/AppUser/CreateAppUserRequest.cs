
namespace DeviceLog.Contracts.Contracts.Request.AppUser
{
    /// <summary>
    /// Admin request to create a user with any role.
    /// </summary>
    public record CreateAppUserRequest(string Email, string Password, string Name, string Role);
}