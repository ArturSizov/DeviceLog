using FluentValidation;
using DeviceLog.Application.Properties;
using DeviceLog.Contracts.Contracts.Request;

namespace DeviceLog.Application.Validations.Auth
{
    /// <summary>
    /// Validator for verifying user login credentials format.
    /// </summary>
    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithName(Resource.Password);
        }
    }
}
