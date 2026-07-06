using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DeviceLog.Api.Filters
{
    public class ValidationFilter : IAsyncActionFilter
    {
        /// <summary>
        /// An asynchronous action filter that automatically intercepts incoming HTTP requests to validate DTO models.
        /// Dynamically resolves matching FluentValidation validators and populates the <see cref="Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary"/>.
        /// </summary>
        private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationFilter"/> class.
        /// </summary>
        /// <param name="serviceProvider">The root service provider used to locate registered FluentValidation instances.</param>
        public ValidationFilter(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Automatically executes before the controller action is invoked.
        /// Inspects action arguments, triggers validation logic, and halts execution if constraints are violated.
        /// </summary>
        /// <param name="context">The context environment for the executing action.</param>
        /// <param name="next">The delegate to execute the next pipeline step or action itself.</param>
        /// <returns>A task representing the asynchronous filter execution cycle.</returns>
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            foreach (var argument in context.ActionArguments.Values)
            {
                if (argument == null) continue;

                var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
                if (_serviceProvider.GetService(validatorType) is IValidator validator)
                {
                    var validationContext = new ValidationContext<object>(argument);
                    var validationResult = await validator.ValidateAsync(validationContext);

                    if (!validationResult.IsValid)
                    {
                        foreach (var error in validationResult.Errors)
                            context.ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

                    }
                }
            }

            if (!context.ModelState.IsValid)
                return;

            await next();
        }
    }
}
