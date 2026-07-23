namespace DeviceLog.Contracts.DTO.Device
{
    public class UserWithDevicesCountDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = null!;
        public Guid AppUserId { get; init; }
        public bool IsDeleted { get; init; }
        public int DeviceCount { get; init; }
        public DateTimeOffset CreatedAt { get; init; }
    }
}
