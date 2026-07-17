namespace DeviceLog.Contracts.Contracts.Request.Device
{
    /// <summary>
    /// Request model my device.
    /// </summary>
    /// <param name="Name"></param>
    /// <param name="Ip"></param>
    /// <param name="Location"></param>
    /// <param name="IsMonitoringEnabled"></param>
    public record MyDeviceRequest(string Name, string Ip, string? Location, bool IsMonitoringEnabled);
}
