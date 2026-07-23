namespace DeviceLog.Domain.Models
{
    public class UserModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public bool IsDeleted { get; set;  }
        public Guid AppUserId { get; set; }
        public int PollingIntervalSeconds { get; set; } = 30;
        public int DeviceCount { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}