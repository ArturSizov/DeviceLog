using DeviceLog.Application.Features.Commands.User;
using DeviceLog.Contracts.Errors;
using FluentValidation;

namespace DeviceLog.Application.Validations.User
{
    /// <summary>
    /// Validates cange password command payload integrity.
    /// </summary>
    public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
    {
        public ChangePasswordCommandValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty()
                .WithErrorCode(ErrorCodes.PasswordTooShort)
                .WithMessage("Current password is required");

            RuleFor(x => x.NewPassword)
                .NotEmpty()
                .WithErrorCode(ErrorCodes.PasswordTooShort)
                .WithMessage("New password is required")
                .MinimumLength(6)
                .WithErrorCode(ErrorCodes.PasswordTooShort)
                .WithMessage("Password must be at least 6 characters")
                .NotEqual(x => x.CurrentPassword)
                .WithErrorCode(ErrorCodes.PasswordMismatch)
                .WithMessage("New password must differ from current");
        }
    }
}
