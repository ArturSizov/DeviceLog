using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Errors;
using FluentValidation;

namespace DeviceLog.Application.Validations.Device
{
    /// <summary>
    /// Validates <see cref="UpdateMyDeviceCommand"/> with machine-readable error codes.
    /// Executes in MediatR pipeline before command handler.
    /// </summary>
    public class UpdateDeviceCommandValidator : AbstractValidator<UpdateDeviceCommand>
    {
        public UpdateDeviceCommandValidator(IValidator<string> ipValidator, IUnitOfWork unitOfWork)
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithErrorCode(ErrorCodes.NameRequired)
                .WithMessage("Device name is required")
                .MinimumLength(2)
                .WithErrorCode(ErrorCodes.ValidationFailed)
                .WithMessage("Device name must be at least 2 characters")
                .MaximumLength(100)
                .WithErrorCode(ErrorCodes.MaxLengthExceeded)
                .WithMessage("Device name must not exceed 100 characters");

            RuleFor(x => x.Ip)
                .SetValidator(ipValidator);

            RuleFor(x => x.UserId)
                .NotNull()
                .WithErrorCode(ErrorCodes.UserIdRequired)
                .WithMessage("The User ID must be filled in")
                .MustAsync(async (userId, ct) =>
         await unitOfWork.UsersRepository.ExistsUserAsync(userId, ct))
                .WithErrorCode(ErrorCodes.UserNotFound)
                .WithMessage("Specified user does not exist");
        }
    }
}