using DeviceLog.Application.Features.Commands.User;
using DeviceLog.Contracts.Errors;
using FluentValidation;

namespace DeviceLog.Application.Validations.User
{
    /// <summary>
    /// Validates login command payload integrity.
    /// </summary>
    public class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
    {
        public LoginUserCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithErrorCode(ErrorCodes.EmailRequired)
                .WithMessage("Email is required")
                .EmailAddress()
                .WithErrorCode(ErrorCodes.InvalidEmail)
                .WithMessage("Invalid email format");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithErrorCode(ErrorCodes.PasswordTooShort)
                .WithMessage("Password is required");
        }
    }
}
