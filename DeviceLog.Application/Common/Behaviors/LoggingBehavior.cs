using DeviceLog.Application.Common.Interfaces;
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
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
        {
            var requestName = typeof(TRequest).Name;

            if (request is IContainsPassword)
                _logger.LogInformation("Executing {RequestName} (password hidden)", requestName);
            else
                _logger.LogInformation("Executing {RequestName}: {@Request}", requestName, request);

            var stopwatch = Stopwatch.StartNew();

            try
            {
                var response = await next(ct);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{RequestName} failed", requestName);
                throw;
            }
            finally
            {
                stopwatch.Stop();

                if (stopwatch.ElapsedMilliseconds > 500)
                    _logger.LogWarning("{RequestName} took {Elapsed}ms", requestName, stopwatch.ElapsedMilliseconds);
                else
                    _logger.LogInformation("{RequestName} completed in {Elapsed}ms", requestName, stopwatch.ElapsedMilliseconds);
            }
        }
    }
}
