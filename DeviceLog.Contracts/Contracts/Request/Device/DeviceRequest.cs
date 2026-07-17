namespace DeviceLog.Contracts.Contracts.Request.Device
{
    /// <summary>
    ///  Request model device.
    /// </summary>
    /// <param name="Name"></param>
    /// <param name="Ip"></param>
    /// <param name="UserId"></param>
    /// <param name="Location"></param>
    /// <param name="IsMonitoringEnabled"></param>
    public record DeviceRequest(string Name, string Ip, Guid? UserId, string? Location, bool IsMonitoringEnabled);
}
