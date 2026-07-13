using DeviceLog.Application.Features.Commands.User;
using DeviceLog.Contracts.Errors;
using FluentValidation;

namespace DeviceLog.Application.Validations.User
{
    /// <summary>
    /// Validates <see cref="UpdateMyProfileCommand"/> with machine-readable error codes.
    /// Executes in MediatR pipeline before command handler.
    /// </summary>
    public class UpdateMyProfileCommandValidator : AbstractValidator<UpdateMyProfileCommand>
    {
        public UpdateMyProfileCommandValidator()
        {
            RuleFor(x => x.Name)
               .NotEmpty()
               .WithErrorCode(ErrorCodes.NameRequired)
               .WithMessage("User name is required")
               .WithErrorCode(ErrorCodes.ValidationFailed)
               .WithMessage("User name must be at least 2 characters")
               .MaximumLength(100)
               .WithErrorCode(ErrorCodes.MaxLengthExceeded)
               .WithMessage("User name must not exceed 100 characters");
        }
    }
}
