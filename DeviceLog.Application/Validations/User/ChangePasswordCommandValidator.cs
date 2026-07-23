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
                .MinimumLength(8)
                .WithErrorCode(ErrorCodes.PasswordTooShort)
                .WithMessage("Password must be at least 8 characters")
                .Matches("[A-Z]")
                .WithErrorCode(ErrorCodes.PasswordTooShort)
                .WithMessage("Password must contain at least one uppercase letter")
                .Matches("[a-z]")
                .WithErrorCode(ErrorCodes.PasswordTooShort)
                .WithMessage("Password must contain at least one lowercase letter")
                .Matches("[0-9]")
                .WithErrorCode(ErrorCodes.PasswordTooShort)
                .WithMessage("Password must contain at least one digit")
                .Matches("[^a-zA-Z0-9]")
                .WithErrorCode(ErrorCodes.PasswordTooShort)
                .WithMessage("Password must contain at least one special character")
                .NotEqual(x => x.CurrentPassword)
                .WithErrorCode(ErrorCodes.PasswordMismatch)
                .WithMessage("New password must differ from current");
        }
    }
}
