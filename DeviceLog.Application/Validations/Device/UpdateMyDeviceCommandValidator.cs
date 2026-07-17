using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Contracts.Errors;
using FluentValidation;

namespace DeviceLog.Application.Validations.Device
{
    /// <summary>
    /// Validates <see cref="UpdateMyDeviceCommand"/> with machine-readable error codes.
    /// Executes in MediatR pipeline before command handler.
    /// </summary>
    public class UpdateMyDeviceCommandValidator : AbstractValidator<UpdateMyDeviceCommand>
    {
        public UpdateMyDeviceCommandValidator(IValidator<string> ipValidator)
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
        }
    }
}