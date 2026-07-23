using DeviceLog.Contracts.Contracts.Response.Device;

namespace DeviceLog.Contracts.Contracts.Response.AppUser
{
    public class PaginatedDevicesResponse
    {
        public IEnumerable<AdminDeviceResponse> Items { get; init; } = [];
        public int TotalCount { get; init; }
        public int Page { get; init; }
        public int PageSize { get; init; }
        public bool HasNextPage => Page * PageSize < TotalCount;
        public bool HasPreviousPage => Page > 1;
    }
}
