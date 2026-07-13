using DeviceLog.Contracts.Errors;
using FluentValidation;

namespace DeviceLog.Application.Validations.Device
{
    /// <summary>
    /// Validates IP address format.
    /// </summary>
    public class IpAddressValidator : AbstractValidator<string>
    {
        public IpAddressValidator()
        {
            RuleFor(x => x)
                .NotEmpty()
                .WithErrorCode(ErrorCodes.IpAddressRequired)
                .WithMessage("IP address is required")
                .Matches(@"^(\d{1,3}\.){3}\d{1,3}$")
                .WithErrorCode(ErrorCodes.InvalidIpAddress)
                .WithMessage("Invalid IP address format");
        }
    }
}