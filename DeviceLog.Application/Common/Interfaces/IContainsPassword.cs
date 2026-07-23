namespace DeviceLog.Application.Common.Interfaces
{
    /// <summary>
    /// Marker interface for commands containing sensitive password data.
    /// Prevents logging of request body in LoggingBehavior.
    /// </summary>
    public interface IContainsPassword
    {
    }
}
