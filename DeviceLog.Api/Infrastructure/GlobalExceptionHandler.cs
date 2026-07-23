using DeviceLog.Application.Common.Exceptions;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Errors;
using Microsoft.AspNetCore.Diagnostics;
using Npgsql;
using System.Net;

namespace DeviceLog.Api.Infrastructure
{
    /// <summary>
    /// Global exception handler that intercepts all unhandled application exceptions.
    /// Converts exceptions into standardized JSON responses with error codes.
    /// </summary>
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="GlobalExceptionHandler"/> class.
        /// </summary>
        /// <param name="logger">Application logging service.</param>
        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        /// <inheritdoc/>
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext,Exception exception, CancellationToken ct)
        {
            httpContext.Response.ContentType = "application/json";

            var (statusCode, response) = exception switch
            {
                // FluentValidation errors
                ValidationAppException validationException => (
                    StatusCodes.Status400BadRequest,
                    BaseResponse.ValidationError(validationException.Errors)
                ),

                // Unauthorized
                UnauthorizedAccessException => (
                    StatusCodes.Status401Unauthorized,
                    BaseResponse.ValidationError("Auth", ErrorCodes.Unauthorized, "User is not authenticated")
                ),

                // Database unavailable (Docker / connection refused)
                NpgsqlException or InvalidOperationException
                    when exception.Message.Contains("refused") || exception.Message.Contains("Npgsql") => (
                    StatusCodes.Status503ServiceUnavailable,
                    BaseResponse.Failure("Database is temporarily unavailable. Please try again later.")
                ),

                // Resource not found
                NotFoundException notFoundEx => (
                    StatusCodes.Status404NotFound,
                    BaseResponse.Failure(notFoundEx.Message)
                ),

                OperationCanceledException => (
                    StatusCodes.Status499ClientClosedRequest,
                    null
                ),

                // Everything else
                _ => (
                    StatusCodes.Status500InternalServerError,
                    BaseResponse.Failure("An unexpected server error occurred")
                )
            };

            // Logging
            if (statusCode >= 500)
                _logger.LogError(exception, "Server error {StatusCode}: {Path}", statusCode, httpContext.Request.Path);
            else if (statusCode == StatusCodes.Status401Unauthorized)
                _logger.LogWarning("Unauthorized access: {Path}", httpContext.Request.Path);
            else
                _logger.LogWarning("Client error {StatusCode}: {Path} — {Message}", statusCode, httpContext.Request.Path, exception.Message);

            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/json";

            await httpContext.Response.WriteAsJsonAsync(response, ct);

            return true;
        }
    }
}