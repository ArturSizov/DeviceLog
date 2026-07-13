using DeviceLog.Application.Features.Commands.AppUser;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Errors;
using FluentValidation;

namespace DeviceLog.Application.Validations.AppUser
{
    /// <summary>
    /// Validates <see cref="UpdateAppUserCommand"/> with machine-readable error codes.
    /// Executes in MediatR pipeline before command handler.
    /// </summary>
    public class UpdateAppUserCommandValidator : AbstractValidator<UpdateAppUserCommand>
    {
        public UpdateAppUserCommandValidator(IUnitOfWork unitOfWork)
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

            RuleFor(x => x.AppUserId)
               .MustAsync(async (appUserId, ct) =>
                   await unitOfWork.UsersRepository.ExistsAppUserAsync(appUserId, ct))
               .WithErrorCode(ErrorCodes.UserNotFound)
               .WithMessage("Specified user does not exist");
        }
    }
}
