using DeviceLog.Infrastructure.Identity.Users;

namespace DeviceLog.Infrastructure.Identity.Supply
{
    public class UserEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public Guid AppUserId { get; set; }
        public AppUser AppUser { get; set; } = null!;
        public ICollection<DeviceEntity> Devices { get; set; } = [];
        public bool IsDeleted { get; set; }
        public int PollingIntervalSeconds { get; set; } = 30;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
