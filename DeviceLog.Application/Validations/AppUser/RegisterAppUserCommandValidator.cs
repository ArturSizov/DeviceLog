using DeviceLog.Application.Features.Commands.AppUser;
using DeviceLog.Contracts.Errors;
using FluentValidation;

namespace DeviceLog.Application.Validations.AppUser
{
    /// <summary>
    ///  Validates registration app user command payload integrity.
    /// </summary>
    public class RegisterAppUserCommandValidator : AbstractValidator<RegisterAppUserCommand>
    {
        public RegisterAppUserCommandValidator()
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
                .WithMessage("Password is required")
                .MinimumLength(6)
                .WithErrorCode(ErrorCodes.PasswordTooShort)
                .WithMessage("Password must be at least 6 characters");
        }
    }
}
