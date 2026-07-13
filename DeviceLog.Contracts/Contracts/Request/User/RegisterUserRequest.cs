namespace DeviceLog.Contracts.Contracts.Request.User
{
    /// <summary>
    /// Represents the registration request payload.
    /// </summary>
    public record RegisterUserRequest(string Email, string Password, string Name);
}