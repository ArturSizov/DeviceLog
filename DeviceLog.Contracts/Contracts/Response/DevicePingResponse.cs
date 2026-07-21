namespace DeviceLog.Contracts.Contracts.Response
{
    public class DevicePingResponse
    {
        public string Ip { get; init; } = null!;
        public bool IsAvailable { get; init; }
        public long? LatencyMs { get; init; }
    }
}
