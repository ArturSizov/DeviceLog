using DeviceLog.Contracts.Contracts.Response;
using FluentValidation;
using MediatR;

namespace DeviceLog.Application.Common.Behaviors
{
    /// <summary>
    /// MediatR pipeline behavior for request validation.
    /// Returns structured validation errors without throwing exceptions.
    /// </summary>
    /// <typeparam name="TRequest">Command/Query type.</typeparam>
    /// <typeparam name="TResponse">Response type.</typeparam>
    public class ValidationBehavior<TRequest, TResponse>
     : IPipelineBehavior<TRequest, TResponse>
     where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
            => _validators = validators;

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            if (!_validators.Any())
                return await next();

            var context = new ValidationContext<TRequest>(request);
            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken))
            );

            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .GroupBy(
                    x => x.PropertyName,
                    x => $"[{x.ErrorCode}] {x.ErrorMessage}",
                    (propertyName, errorMessages) => new
                    {
                        Property = propertyName,
                        Errors = errorMessages.ToArray()
                    }
                )
                .ToDictionary(
                    x => x.Property,
                    x => x.Errors
                );

            if (failures.Count > 0)
                return CreateValidationError(failures);

            return await next(cancellationToken);
        }

        private static TResponse CreateValidationError(Dictionary<string, string[]> errors)
        {
            var responseType = typeof(TResponse);

            if (responseType == typeof(BaseResponse))
                return (TResponse)(object)BaseResponse.ValidationError(errors);

            if (responseType.IsGenericType &&
                responseType.GetGenericTypeDefinition() == typeof(BaseResponse<>))
            {
                var dataType = responseType.GetGenericArguments()[0];
                var genericType = typeof(BaseResponse<>).MakeGenericType(dataType);
                var method = genericType.GetMethod("ValidationError", [typeof(Dictionary<string, string[]>)]);

                return (TResponse)method!.Invoke(null, [errors])!;
            }

            if (responseType == typeof(BaseIdResponse))
                return (TResponse)(object)BaseIdResponse.ValidationError(errors);

            throw new InvalidOperationException(
                $"Cannot create validation error response for {responseType.Name}");
        }
    }
}