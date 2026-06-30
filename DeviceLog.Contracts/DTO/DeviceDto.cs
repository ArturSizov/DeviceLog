namespace DeviceLog.Contracts.DTO
{
    public class DeviceDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public Guid UserId { get; set; }
        public string Location { get; set; } = null!;
    }
}
