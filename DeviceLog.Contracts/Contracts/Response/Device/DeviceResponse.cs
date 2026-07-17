namespace DeviceLog.Contracts.Contracts.Response.Device
{
    public class DeviceResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Ip { get; set; } = null!;
        public string? Location { get; set; }
        public bool IsOnline { get; set; }
        public bool IsMonitoringEnabled { get; set; }
    }
}
