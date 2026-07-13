namespace DeviceLog.Contracts.Contracts.Request.User
{
    /// <summary>
    /// Represents the password change request payload.
    /// </summary>
    public record ChangePasswordRequest(string CurrentPassword, string NewPassword);
}