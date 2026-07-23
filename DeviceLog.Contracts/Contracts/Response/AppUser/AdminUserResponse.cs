namespace DeviceLog.Contracts.Contracts.Response.AppUser
{
    public class AdminUserResponse
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = null!;
        public string Email { get; init; } = null!;
        public int DeviceCount { get; init; }
        public int PollingIntervalSeconds { get; set; }
        public DateTimeOffset CreatedAt { get; init; }
        public bool IsActive { get; init; }
        public bool IsBlocked { get; init; }
        public IList<string> Roles { get; init; } = [];
        public DateTimeOffset? LastLoginAt { get; init; }
    }
}
