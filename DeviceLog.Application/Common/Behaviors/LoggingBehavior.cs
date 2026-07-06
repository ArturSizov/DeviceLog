using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text.Json;

namespace DeviceLog.Application.Common.Behaviors
{
    /// <summary>
    /// A generic MediatR pipeline behavior responsible for centralized, automatic request logging and performance profiling.
    /// Intercepts every Command and Query before and after execution.
    /// </summary>
    /// <typeparam name="TRequest">The type of the incoming MediatR request wrapper.</typeparam>
    /// <typeparam name="TResponse">The type of the expected application execution response payload.</typeparam>
    public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="LoggingBehavior{TRequest, TResponse}"/> class.
        /// </summary>
        public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Pipelines the execution flow to automatically wrap business handers with logging traces.
        /// </summary>
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var requestName = typeof(TRequest).Name;

            // Serialize request payload to JSON for diagnostic trace safety (avoid logs configuration leak)
            var requestJson = JsonSerializer.Serialize(request);

            _logger.LogInformation("Handling MediatR Action: {RequestName}. Payload data: {RequestJson}", requestName, requestJson);

            // Start system performance internal stopwatch metrics profiling
            var stopwatch = Stopwatch.StartNew();

            TResponse response;
            try
            {
                // Move execution forward to the actual target Handler (e.g., CreateDeviceHandler)
                response = await next();
            }
            catch (Exception ex)
            {
                // Log infrastructure execution faults before bubbling the exception up to GlobalExceptionHandler
                _logger.LogError(ex, "MediatR Action {RequestName} failed with an unhandled domain exception.", requestName);
                throw;
            }
            finally
            {
                stopwatch.Stop();
            }

            // Profile slow running database/network execution inquiries warnings thresholds
            if (stopwatch.ElapsedMilliseconds > 500)
            {
                _logger.LogWarning("Performance Alert: MediatR Action {RequestName} took {Elapsed}ms to finish execution loop.",
                    requestName, stopwatch.ElapsedMilliseconds);
            }
            else
            {
                _logger.LogInformation("Successfully completed MediatR Action: {RequestName} in {Elapsed}ms.",
                    requestName, stopwatch.ElapsedMilliseconds);
            }

            return response;
        }
    }
}
