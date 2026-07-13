namespace DeviceLog.Contracts.Contracts.Request.AppUser
{
    /// <summary>
    /// It represents a payload containing a request to update a app user.
    /// </summary>
    public record UpdateAppUserRequest(string Name, Guid AppUserId, bool IsDeleted);
}
