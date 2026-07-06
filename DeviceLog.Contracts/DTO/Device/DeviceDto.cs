namespace DeviceLog.Contracts.DTO.Device
{
    public class DeviceDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Ip { get; set; } = null!;
        public Guid UserId { get; set; }
        public string? Location { get; set; }
        public bool IsOnline { get; set; }
        public bool IsMonitoringEnabled { get; set; }
    }
}
