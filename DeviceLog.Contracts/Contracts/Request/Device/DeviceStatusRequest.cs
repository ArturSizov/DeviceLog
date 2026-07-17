namespace DeviceLog.Contracts.Contracts.Request.Device
{
    /// <summary>
    /// Request model for updating status a device.
    /// </summary>
    /// <param name="IsOnline"></param>
    public record DeviceStatusRequest(Guid? UserId, bool IsOnline);
}
