namespace DeviceLog.Contracts.DTO.User
{
    public class RegisterUserDto
    {
        public string Email { get; init; } = null!;
        public string Password { get; init; } = null!;
        public string UserName { get; init; } = null!;
        public string? Location { get; init; }
    }
}
