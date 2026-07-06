using DeviceLog.Application.Common.Exceptions;
using DeviceLog.Contracts.Contracts.Response;
using Microsoft.AspNetCore.Diagnostics;
using System.Net;

namespace DeviceLog.Api.Infrastructure
{
    /// <summary>
    /// Global exception handler that intercepts all unhandled application exceptions.
    /// Converts server crashes into a standardized, production-safe JSON response format.
    /// </summary>
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="GlobalExceptionHandler"/> class.
        /// </summary>
        /// <param name="logger">The application logging subsystem service.</param>
        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Asynchronously tries to handle the thrown exception within the ASP.NET Core request pipeline.
        /// Logs the stack trace and serializes a clean error payload for the frontend client.
        /// </summary>
        /// <param name="httpContext">The encapsulated HTTP-specific information about the current request.</param>
        /// <param name="exception">The unhandled runtime exception object.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>
        /// A task that represents the asynchronous check operation. 
        /// Returns <see langword="true"/> if the exception was successfully handled; otherwise, <see langword="false"/>.
        /// </returns>
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            // Check if the thrown exception is our specific business validation fault
            if (exception is ValidationAppException validationException)
            {
                _logger.LogWarning("Validation failure occurred for request path: {Path}", httpContext.Request.Path);

                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                httpContext.Response.ContentType = "application/json";

                // Map the exception's internal errors dictionary to your custom BaseResponse contract!
                var validationResponse = BaseResponse.ValidationError(validationException.Errors);

                await httpContext.Response.WriteAsJsonAsync(validationResponse, cancellationToken);
                return true;
            }

            // Log the detailed exception trace so the server administrator can debug it via console/files
            _logger.LogError(exception, "An unhandled exception occurred: {Message}", exception.Message);

            // Establish standard HTTP response settings for an internal server crash (HTTP 500)
            httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            httpContext.Response.ContentType = "application/json";

            // Format the final payload using your custom structured BaseResponse contract
#if DEBUG
            // In DEBUG development environment, provide detailed error information for faster debugging
            var errorMessage = $"An unexpected server error occurred: {exception.Message}";
            var response = BaseResponse.Failure([errorMessage, exception.StackTrace ?? string.Empty]);
#else
            // In RELEASE production environment, conceal internal code implementation specifics for system security
            var response = BaseResponse.Failure("An unexpected error occurred on the server.");
#endif

            // Serialize the typed response instance directly into the HTTP response stream
            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

            // Return true to signal the pipeline context that this error is fully processed and shouldn't bubble up further
            return true;
        }
    }
}
