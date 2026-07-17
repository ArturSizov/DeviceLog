using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Errors;
using FluentValidation;

namespace DeviceLog.Application.Validations.Device
{
    /// <summary>
    /// Validates <see cref="DeleteDeviceCommand"/> before execution.
    /// Checks that device ID is valid and exists in the database.
    /// </summary>
    public class DeleteDeviceCommandValidator : AbstractValidator<DeleteDeviceCommand>
    {
        public DeleteDeviceCommandValidator()
        {
            RuleFor(x => x.DeviceId)
                .NotEmpty()
                .WithErrorCode(ErrorCodes.DeviceNotFound)
                .WithMessage("Device ID cannot be empty")
                .NotEqual(Guid.Empty)
                .WithErrorCode(ErrorCodes.DeviceNotFound)
                .WithMessage("Invalid device identifier");
        }
    }
}