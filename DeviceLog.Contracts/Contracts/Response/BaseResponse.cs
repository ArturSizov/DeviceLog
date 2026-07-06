using System.Text.Json.Serialization;

namespace DeviceLog.Contracts.Contracts.Response
{
    /// <summary>
    /// Represents the base structure for all API responses.
    /// Used directly to return operational failures and validation errors.
    /// </summary>
    public class BaseResponse
    {
        /// <summary>
        /// Gets a value indicating whether the operation completed successfully.
        /// </summary>
        /// <example>false</example>
        public bool IsSuccess { get; init; }

        /// <summary>
        /// Gets general error messages describing why the operation failed.
        /// Omitted from JSON if null or empty.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IEnumerable<string>? Errors { get; init; }

        /// <summary>
        /// Gets structured validation errors mapped by property name (e.g., "Ip" -> ["Invalid format"]).
        /// Omitted from JSON if null or empty. Perfect for mobile/frontend form mapping.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, string[]>? ValidationErrors { get; init; }

        protected BaseResponse(bool isSuccess, IEnumerable<string>? errors, Dictionary<string, string[]>? validationErrors = null)
        {
            IsSuccess = isSuccess;
            Errors = errors != null && errors.Any() ? errors : null;
            ValidationErrors = validationErrors != null && validationErrors.Any() ? validationErrors : null;
        }

        public static BaseResponse Failure(string singleError)
            => new(false, [singleError]);

        public static BaseResponse Failure(IEnumerable<string> errors)
            => new(false, errors);

        /// <summary>
        /// Creates a failed response containing precise validation errors for form fields.
        /// </summary>
        public static BaseResponse ValidationError(Dictionary<string, string[]> validationErrors)
            => new(false, null, validationErrors);
    }

    /// <summary>
    /// Represents an API response for resource creation or deletion operations that return only a unique identifier.
    /// Excludes the 'Data' payload property from the schema and JSON structure.
    /// </summary>
    public class BaseIdResponse : BaseResponse
    {
        /// <summary>
        /// Gets the unique identifier of the affected, created, or deleted record.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// Initializes a new successful instance of the <see cref="BaseIdResponse"/> class with an identifier.
        /// </summary>
        /// <param name="id">The unique identifier associated with the success response.</param>
        private BaseIdResponse(Guid id) : base(true, null) => Id = id;

        /// <summary>
        /// Initializes a new failed instance of the <see cref="BaseIdResponse"/> class with general errors.
        /// </summary>
        /// <param name="errors">The collection of error messages generated during execution.</param>
        private BaseIdResponse(IEnumerable<string>? errors) : base(false, errors) => Id = Guid.Empty;

        /// <summary>
        /// Initializes a new failed instance of the <see cref="BaseIdResponse"/> class with specific validation errors.
        /// </summary>
        /// <param name="validationErrors">The dictionary of property-specific validation errors.</param>
        private BaseIdResponse(Dictionary<string, string[]> validationErrors) : base(false, null, validationErrors) => Id = Guid.Empty;

        /// <summary>
        /// Creates a successful response containing only a unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the processed record.</param>
        /// <returns>A successful <see cref="BaseIdResponse"/> containing the ID.</returns>
        public static BaseIdResponse Success(Guid id) => new(id);

        /// <summary>
        /// Creates a failed response containing a single error message typed as <see cref="BaseIdResponse"/>.
        /// </summary>
        /// <param name="singleError">The textual description of the application error.</param>
        /// <returns>A failed <see cref="BaseIdResponse"/> containing the error message.</returns>
        public static new BaseIdResponse Failure(string singleError) => new([singleError]);

        /// <summary>
        /// Creates a failed response containing a collection of structured errors typed as <see cref="BaseIdResponse"/>.
        /// </summary>
        /// <param name="errors">A collection of textual error descriptions.</param>
        /// <returns>A failed <see cref="BaseIdResponse"/> containing the errors collection.</returns>
        public static new BaseIdResponse Failure(IEnumerable<string> errors) => new(errors);

        /// <summary>
        /// Creates a failed response containing field-specific validation errors typed as <see cref="BaseIdResponse"/>.
        /// </summary>
        /// <param name="validationErrors">A dictionary containing field names and their corresponding error messages.</param>
        /// <returns>A failed <see cref="BaseIdResponse"/> containing the validation errors.</returns>
        public static new BaseIdResponse ValidationError(Dictionary<string, string[]> validationErrors) => new(validationErrors);
    }

    /// <summary>
    /// Represents a generic wrapper for API responses that deliver a data payload.
    /// Excludes the 'Id' property from the schema, ensuring a clean object representation.
    /// </summary>
    /// <typeparam name="T">The type of the data transfer object payload.</typeparam>
    public class BaseResponse<T> : BaseResponse
    {
        /// <summary>
        /// Gets the primary data payload object of the operation (e.g., DeviceDto, IEnumerable of UserDto).
        /// This property is omitted from the JSON payload if it is null.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public T? Data { get; init; }

        /// <summary>
        /// Initializes a new successful instance of the <see cref="BaseResponse{T}"/> class with a data payload.
        /// </summary>
        /// <param name="data">The retrieved or processed data payload object.</param>
        private BaseResponse(T data) : base(true, null, null)
        {
            Data = data;
        }

        /// <summary>
        /// Initializes a new failed instance of the <see cref="BaseResponse{T}"/> class with general error messages.
        /// </summary>
        /// <param name="errors">The collection of error messages generated during execution.</param>
        private BaseResponse(IEnumerable<string>? errors) : base(false, errors, null)
        {
            Data = default;
        }

        /// <summary>
        /// Initializes a new failed instance of the <see cref="BaseResponse{T}"/> class with structured validation errors.
        /// </summary>
        /// <param name="validationErrors">Structured dictionary containing precise property-validation error mappings.</param>
        private BaseResponse(Dictionary<string, string[]> validationErrors) : base(false, null, validationErrors)
        {
            Data = default;
        }

        /// <summary>
        /// Creates a successful response containing a data transfer object or a collection.
        /// </summary>
        /// <param name="data">The retrieved data payload object.</param>
        /// <returns>A successful <see cref="BaseResponse{T}"/> wrapping the requested payload data.</returns>
        public static BaseResponse<T> Success(T data) => new(data);

        /// <summary>
        /// Creates a failed response containing a single general error message typed as <see cref="BaseResponse{T}"/>.
        /// </summary>
        /// <param name="singleError">The textual description of the application error.</param>
        /// <returns>A failed <see cref="BaseResponse{T}"/> containing the single error message.</returns>
        public static new BaseResponse<T> Failure(string singleError) => new([singleError]);

        /// <summary>
        /// Creates a failed response containing a collection of structured general errors typed as <see cref="BaseResponse{T}"/>.
        /// </summary>
        /// <param name="errors">A collection of textual error descriptions.</param>
        /// <returns>A failed <see cref="BaseResponse{T}"/> containing the errors collection.</returns>
        public static new BaseResponse<T> Failure(IEnumerable<string> errors) => new(errors);

        /// <summary>
        /// Creates a failed response containing precise key-value validation errors typed as <see cref="BaseResponse{T}"/>.
        /// Highly critical for mapping validation messages to specific UI fields on frontends like Kotlin apps.
        /// </summary>
        /// <param name="validationErrors">A dictionary mapping domain property names to their validation failure reasons.</param>
        /// <returns>A failed <see cref="BaseResponse{T}"/> containing the property-specific validation errors dictionary.</returns>
        public static new BaseResponse<T> ValidationError(Dictionary<string, string[]> validationErrors) => new(validationErrors);
    }
}
