namespace DeviceLog.Contracts.Contracts.Response.AppUser
{
    public class UserProfileResponse
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = null!;
        public string Email { get; init; } = null!;
        public int DeviceCount { get; init; }
        public DateTimeOffset CreatedAt { get; init; }
        public bool IsBlocked { get; init; }
    }
}
