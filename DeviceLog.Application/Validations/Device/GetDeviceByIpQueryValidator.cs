using DeviceLog.Application.Features.Queries.Device;
using FluentValidation;

namespace DeviceLog.Application.Validations.Device
{
    /// <summary>
    /// Validates the <see cref="GetDeviceByIpQuery"/> for admin-level device lookup by IP.
    /// </summary>
    public class GetDeviceByIpQueryValidator : AbstractValidator<GetDeviceByIpQuery>
    {
        public GetDeviceByIpQueryValidator(IValidator<string> ipValidator)
        {
            RuleFor(x => x.Ip)
                .SetValidator(ipValidator);
        }
    }
}
