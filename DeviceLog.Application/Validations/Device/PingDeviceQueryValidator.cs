using DeviceLog.Application.Features.Queries.Device;
using FluentValidation;

namespace DeviceLog.Application.Validations.Device
{
    /// <summary>
    /// Validates the <see cref="PingDeviceQueryValidator"/>ping device lookup by IP.
    /// </summary>
    public class PingDeviceQueryValidator : AbstractValidator<PingDeviceQuery>
    {
        public PingDeviceQueryValidator(IValidator<string> ipValidator)
        {
            RuleFor(x => x.Ip)
                .SetValidator(ipValidator);
        }
    }
}
