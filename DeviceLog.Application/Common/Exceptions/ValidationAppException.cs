namespace DeviceLog.Application.Common.Exceptions
{
    /// <summary>
    /// Custom application exception thrown when business fluent validation constraints fail.
    /// Carries structured property-specific errors to the infrastructure layer.
    /// </summary>
    public class ValidationAppException : Exception
    {
        /// <summary>
        /// Gets the structured dictionary of validation errors (Property Name -> Error Messages).
        /// </summary>
        public Dictionary<string, string[]> Errors { get; }

        public ValidationAppException(Dictionary<string, string[]> errors) : base("One or more validation failures have occurred.")
        {
            Errors = errors;
        }
    }
}
