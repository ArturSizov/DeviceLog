namespace DeviceLog.Contracts.Contracts.Response.Device
{
    public class DeviceResponse
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = null!;
        public string Ip { get; init; } = null!;
        public string? Location { get; init; }
        public bool IsOnline { get; init; }
        public bool IsMonitoringEnabled { get; init; }
        public Guid UserId { get; init; }
        public string UserName { get; init; } = null!;
    }
}
