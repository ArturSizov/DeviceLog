namespace DeviceLog.Contracts.Contracts.Response.Device
{
    public class AdminDeviceResponse : DeviceResponse
    {
        public Guid? UserId { get; init; }
        public string OwnerName { get; init; } = null!;
    }
}
