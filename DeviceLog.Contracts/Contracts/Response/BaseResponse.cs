using System.Text.Json.Serialization;

namespace DeviceLog.Contracts.Contracts.Response
{
    /// <summary>
    /// Represents a single validation error with machine-readable code for frontend localization.
    /// </summary>
    public class ValidationError
    {
        /// <summary>
        /// Machine-readable error code (e.g., "AUTH-001") for frontend localization.
        /// </summary>
        public string Code { get; init; } = string.Empty;

        /// <summary>
        /// Human-readable fallback error message.
        /// </summary>
        public string Message { get; init; } = string.Empty;
    }

    /// <summary>
    /// Base API response without data payload.
    /// Used for operations that return only success/failure status.
    /// </summary>
    public class BaseResponse
    {
        /// <summary>
        /// Indicates whether the operation completed successfully.
        /// </summary>
        public bool IsSuccess { get; init; }

        /// <summary>
        /// Code error
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? ErrorCode { get; init; }

        /// <summary>
        /// General error messages. Omitted from JSON if null or empty.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IEnumerable<string>? Errors { get; init; }

        /// <summary>
        /// Validation errors mapped by property name. Omitted from JSON if null or empty.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, string[]>? ValidationErrors { get; init; }

        /// <summary>
        /// Base constructor for all response types.
        /// </summary>
        protected BaseResponse(bool isSuccess, IEnumerable<string>? errors, Dictionary<string, string[]>? validationErrors = null)
        {
            IsSuccess = isSuccess;
            Errors = errors != null && errors.Any() ? errors : null;
            ValidationErrors = validationErrors != null && validationErrors.Count != 0 ? validationErrors : null;
        }

        /// <summary>
        /// Creates a failed response with a single general error.
        /// </summary>
        public static BaseResponse Failure(string singleError)
            => new(false, [singleError]);

        /// <summary>
        /// Creates a failed response with multiple general errors.
        /// </summary>
        public static BaseResponse Failure(IEnumerable<string> errors)
            => new(false, errors);

        /// <summary>
        /// Creates a failed response with property-specific validation errors.
        /// </summary>
        public static BaseResponse ValidationError(Dictionary<string, string[]> validationErrors)
            => new(false, null, validationErrors);

        /// <summary>
        /// Creates a failed response with a single validation error for a specific property.
        /// </summary>
        /// <param name="key">Property name (e.g., "Email", "Password").</param>
        /// <param name="errorMessage">Error description.</param>
        public static BaseResponse ValidationError(string key, string errorMessage)
            => new(false, null, new Dictionary<string, string[]> { { key, [errorMessage] } });

        /// <summary>
        /// Creates a failed response with a single validation error containing code and message.
        /// </summary>
        /// <param name="key">Property name (e.g., "Email", "Password").</param>
        /// <param name="code">Machine-readable error code (e.g., "AUTH-001").</param>
        /// <param name="message">Human-readable error description.</param>
        public static BaseResponse ValidationError(string key, string code, string message)
            => new(false, null, new Dictionary<string, string[]> { { key, [$"[{code}] {message}"] } });
    }

    /// <summary>
    /// API response for operations that return only a unique identifier.
    /// Used for create, delete, and update confirmations.
    /// </summary>
    public class BaseIdResponse : BaseResponse
    {
        /// <summary>
        /// Unique identifier of the affected entity.
        /// </summary>
        public Guid Id { get; init; }

        private BaseIdResponse(Guid id) : base(true, null) => Id = id;
        private BaseIdResponse(IEnumerable<string>? errors) : base(false, errors) => Id = Guid.Empty;
        private BaseIdResponse(Dictionary<string, string[]> validationErrors) : base(false, null, validationErrors) => Id = Guid.Empty;

        /// <summary>
        /// Creates a successful response with entity identifier.
        /// </summary>
        public static BaseIdResponse Success(Guid id) => new(id);

        /// <summary>
        /// Creates a failed response with a single general error.
        /// </summary>
        public static new BaseIdResponse Failure(string singleError) => new([singleError]);

        /// <summary>
        /// Creates a failed response with multiple general errors.
        /// </summary>
        public static new BaseIdResponse Failure(IEnumerable<string> errors) => new(errors);

        /// <summary>
        /// Creates a failed response with property-specific validation errors.
        /// </summary>
        public static new BaseIdResponse ValidationError(Dictionary<string, string[]> validationErrors) => new(validationErrors);

        /// <summary>
        /// Creates a failed response with a single validation error for a specific property.
        /// </summary>
        public static new BaseIdResponse ValidationError(string key, string errorMessage)
            => new(new Dictionary<string, string[]> { { key, [errorMessage] } });

        /// <summary>
        /// Creates a failed response with a single validation error containing code and message.
        /// </summary>
        /// <param name="key">Property name.</param>
        /// <param name="code">Machine-readable error code.</param>
        /// <param name="message">Human-readable error description.</param>
        public static new BaseIdResponse ValidationError(string key, string code, string message)
            => new(new Dictionary<string, string[]> { { key, [$"[{code}] {message}"] } });
    }

    /// <summary>
    /// Generic API response with data payload.
    /// Used for queries and operations that return domain objects.
    /// </summary>
    /// <typeparam name="T">Type of the data payload.</typeparam>
    public class BaseResponse<T> : BaseResponse
    {
        /// <summary>
        /// Data payload. Omitted from JSON if null.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public T? Data { get; init; }

        private BaseResponse(T data) : base(true, null, null) => Data = data;
        private BaseResponse(IEnumerable<string>? errors) : base(false, errors, null) => Data = default;
        private BaseResponse(Dictionary<string, string[]> validationErrors) : base(false, null, validationErrors) => Data = default;

        /// <summary>
        /// Creates a successful response with data payload.
        /// </summary>
        public static BaseResponse<T> Success(T data) => new(data);

        /// <summary>
        /// Creates a failed response with a single general error.
        /// </summary>
        public static new BaseResponse<T> Failure(string singleError) => new([singleError]);

        /// <summary>
        /// Creates a failed response with multiple general errors.
        /// </summary>
        public static new BaseResponse<T> Failure(IEnumerable<string> errors) => new(errors);

        /// <summary>
        /// Creates a failed response with property-specific validation errors.
        /// </summary>
        public static new BaseResponse<T> ValidationError(Dictionary<string, string[]> validationErrors) => new(validationErrors);

        /// <summary>
        /// Creates a failed response with a single validation error for a specific property.
        /// </summary>
        public static new BaseResponse<T> ValidationError(string key, string errorMessage)
            => new(new Dictionary<string, string[]> { { key, [errorMessage] } });

        /// <summary>
        /// Creates a failed response with a single validation error containing code and message.
        /// </summary>
        /// <param name="key">Property name.</param>
        /// <param name="code">Machine-readable error code.</param>
        /// <param name="message">Human-readable error description.</param>
        public static new BaseResponse<T> ValidationError(string key, string code, string message)
            => new(new Dictionary<string, string[]> { { key, [$"[{code}] {message}"] } });
    }
}