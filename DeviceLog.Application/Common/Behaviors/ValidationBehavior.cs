using DeviceLog.Application.Common.Exceptions;
using FluentValidation;
using MediatR;
namespace DeviceLog.Application.Common.Behaviors
{
    /// <summary>
    /// A generic MediatR pipeline behavior that automatically enforces FluentValidation rules 
    /// on all incoming commands and queries before reaching their handlers.
    /// </summary>
    /// <typeparam name="TRequest">The incoming MediatR request contract.</typeparam>
    /// <typeparam name="TResponse">The expected execution result envelope.</typeparam>
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationBehavior{TRequest, TResponse}"/> class.
        /// Injection of all registered validators matching the request type.
        /// </summary>
        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            // If no validators are registered for this specific command, skip to the next step
            if (!_validators.Any())
                return await next();


            // Execute all matching validation rules asynchronously
            var context = new ValidationContext<TRequest>(request);
            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken))
            );

            // Group all failures by property name into a dictionary format
            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .GroupBy(
                    x => x.PropertyName,
                    x => x.ErrorMessage,
                    (propertyName, errorMessages) => new { propertyName, errorMessages }
                )
                .ToDictionary(
                    x => x.propertyName,
                    x => x.errorMessages.ToArray()
                );

            // If any validation constraints are violated, halt execution and throw the custom exception
            if (failures.Count > 0)
                throw new ValidationAppException(failures);


            // Continue down the pipeline to the handler if everything is valid
            return await next(cancellationToken);
        }
    }
}
