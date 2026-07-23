namespace DeviceLog.Contracts.Contracts.Response
{
    public class MyProfileResponse
    {
        public string Name { get; init; } = null!;
        public string Email { get; init; } = null!;
        public int DeviceCount { get; init; }
        public DateTimeOffset CreatedAt { get; init; }
        public bool IsBlocked { get; init; }
    }
}
