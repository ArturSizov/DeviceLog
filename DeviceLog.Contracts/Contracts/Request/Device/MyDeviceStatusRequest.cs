namespace DeviceLog.Contracts.Contracts.Request.Device
{
    /// <summary>
    /// Request model for updating status a my device.
    /// </summary>
    /// <param name="IsOnline"></param>
    public record MyDeviceStatusRequest(bool IsOnline);
}
