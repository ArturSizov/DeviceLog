using DeviceLog.Contracts.Errors;
using FluentValidation;
using System.Net;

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
                .Must(BeValidIpv4OrIpv6)
                .WithErrorCode(ErrorCodes.InvalidIpAddress)
                .WithMessage("Invalid IP address format");
        }

        private static bool BeValidIpv4OrIpv6(string ip)
        {
            if (!IPAddress.TryParse(ip, out var address))
                return false;
            return ip.Contains('.') || ip.Contains(':');
        }
    }
}