namespace DeviceLog.Contracts.Contracts.Response.AppUser
{
    public class RegisterUserResponse
    {
        public Guid UserId { get; init; }
        public Guid AppUserId { get; init; }
        public string Email { get; init; } = null!;
        public string Name { get; init; } = null!;
        public string Token { get; init; } = null!;
    }
}
