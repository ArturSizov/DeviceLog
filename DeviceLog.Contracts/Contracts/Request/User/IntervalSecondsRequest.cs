namespace DeviceLog.Contracts.Contracts.Request.User
{
    /// <summary>
    /// Request model for updating the device polling interval.
    /// </summary>
    /// <param name="Seconds">Polling interval in seconds. Must be at least 10.</param>
    public record IntervalSecondsRequest(int Seconds);
}
