using DeviceLog.Application.Properties;
using FluentValidation;
using System.Net;

namespace DeviceLog.Application.Validations.Device
{
    /// <summary>
    /// Validator for checking the correctness of an IPv4 or IPv6 address string.
    /// </summary>
    public class IpAddressValidator : AbstractValidator<string>
        {
            public IpAddressValidator()
            {
                RuleFor(ip => ip)
                    .NotEmpty()
                    .WithMessage(Resource.IPAddressCannotBeEmpty)
                    .Must(BeAValidIpAddress)
                    .WithMessage(Resource.SpecifiedTextIsNotValidIPAddress);
            }

            /// <summary>
            /// Business rule to verify if the string can be parsed into a valid network IP address.
            /// </summary>
            private bool BeAValidIpAddress(string ip)
                => IPAddress.TryParse(ip, out _);
    }
    }
