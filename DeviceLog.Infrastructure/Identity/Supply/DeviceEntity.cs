namespace DeviceLog.Infrastructure.Identity.Supply
{
    public class DeviceEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Ip { get; set; } = null!;
        public string? Location { get; set; }
        public bool IsOnline { get; set; }
        public bool IsMonitoringEnabled { get; set; }
        public required Guid? UserId { get; set; }
        public UserEntity User { get; set; } = null!;
        public DateTimeOffset? LastSeen { get; set; }
    }
}
