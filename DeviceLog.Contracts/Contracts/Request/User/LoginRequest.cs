namespace DeviceLog.Contracts.Contracts.Request.User
{
    /// <summary>
    /// Represents the login request payload.
    /// </summary>
    public record LoginRequest(string Email, string Password);
}