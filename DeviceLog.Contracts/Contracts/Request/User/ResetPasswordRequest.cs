namespace DeviceLog.Contracts.Contracts.Request.User
{
    public record ResetPasswordRequest(string Email, string Token, string NewPassword);
}
