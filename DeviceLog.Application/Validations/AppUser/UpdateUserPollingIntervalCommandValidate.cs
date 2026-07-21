using DeviceLog.Application.Features.Commands.AppUser;
using DeviceLog.Contracts.Errors;
using FluentValidation;

namespace DeviceLog.Application.Validations.AppUser
{
    /// <summary>
    /// Validates the <see cref="UpdateUserPollingIntervalCommand"/> to ensure the polling interval is at least 10 seconds.
    /// </summary>
    public class UpdateUserPollingIntervalCommandValidate : AbstractValidator<UpdateUserPollingIntervalCommand>
    {
        public UpdateUserPollingIntervalCommandValidate()
        {
            RuleFor(x => x.Seconds)
              .NotEmpty()
              .WithErrorCode(ErrorCodes.ValidationFailed)
              .WithMessage("Polling interval is required")
              .GreaterThanOrEqualTo(10)
              .WithErrorCode(ErrorCodes.ValidationFailed)
              .WithMessage("Polling interval must be at least 10 seconds");
        }
    }
}
