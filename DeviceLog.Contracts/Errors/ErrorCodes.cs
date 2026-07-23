namespace DeviceLog.Contracts.Errors
{
    /// <summary>
    /// Machine-readable error codes for API responses.
    /// Frontend uses these for localization and field mapping.
    /// </summary>
    public static class ErrorCodes
    {
        // Auth
        public const string InvalidCredentials = "AUTH-001";
        public const string AccountDeactivated = "AUTH-002";
        public const string EmailAlreadyExists = "AUTH-003";
        public const string PasswordTooShort = "AUTH-004";
        public const string PasswordMismatch = "AUTH-005";
        public const string TokenExpired = "AUTH-006";
        public const string Unauthorized = "AUTH-007";
        public const string Forbidden = "AUTH-008";
        public const string NotFound = "AUTH-009";

        // User
        public const string UserNotFound = "USER-001";
        public const string NameRequired = "USER-002";
        public const string EmailRequired = "USER-003";
        public const string InvalidEmail = "USER-004";
        public const string UserAlreadyBlocked = "USER-005";
        public const string UserAlreadyUnblocked = "USER-006";
        public const string UserIdRequired = "USER-007";

        // Role
        public const string RoleNotFound = "ROLE-001";
        public const string RoleAlreadyExists = "ROLE-002";

        // Device
        public const string DeviceNotFound = "DEV-001";
        public const string DeviceOffline = "DEV-002";
        public const string DeviceAlreadyExists = "DEV-003";
        public const string IpAddressRequired = "DEV-004";
        public const string InvalidIpAddress = "DEV-005";
        public const string DeviceNotAccessible = "DEV-006";
        public const string MonitoringAlreadyEnabled = "DEV-007";
        public const string DeviceIdRequired = "DEV-008";

        // Validation
        public const string ValidationFailed = "VAL-001";
        public const string RequiredField = "VAL-002";
        public const string MaxLengthExceeded = "VAL-003";
    }
}