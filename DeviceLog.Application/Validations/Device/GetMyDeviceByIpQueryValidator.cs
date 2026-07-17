using DeviceLog.Application.Features.Queries.Device;
using FluentValidation;

namespace DeviceLog.Application.Validations.Device
{
    /// <summary>
    /// Validates the <see cref="GetMyDeviceByIpQuery"/> to ensure IP format is correct.
    /// Ownership is verified in the handler, not here.
    /// </summary>
    public class GetMyDeviceByIpQueryValidator : AbstractValidator<GetMyDeviceByIpQuery>
    {
        public GetMyDeviceByIpQueryValidator(IValidator<string> ipValidator)
        {
            RuleFor(x => x.Ip)
                .SetValidator(ipValidator);
        }
    }
}
