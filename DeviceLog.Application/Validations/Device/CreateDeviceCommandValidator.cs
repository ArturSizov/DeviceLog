using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Application.Properties;
using FluentValidation;

namespace DeviceLog.Application.Validations.Device
{
    /// <summary>
    /// Validator responsible for enforcing business rules and format constraints on the <see cref="CreateDeviceCommand"/>.
    /// Executes automatically within the MediatR pipeline before the corresponding command handler is invoked.
    /// </summary>
    public class CreateDeviceCommandValidator : AbstractValidator<CreateDeviceCommand>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDeviceCommandValidator"/> class.
        /// Uses dependency injection to compose structural validators for advanced properties like IP addresses.
        /// </summary>
        /// <param name="ipValidator">The injected validator instance responsible for checking individual IP address strings.</param>
        public CreateDeviceCommandValidator(IValidator<string> ipValidator, IUnitOfWork unitOfWork)
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithName(Resource.Name)
                .MinimumLength(2)
                .MaximumLength(100);

            RuleFor(x => x.Ip)
                .SetValidator(ipValidator);

            RuleFor(x => x.UserId)
                .MustAsync(async (userId, cancellationToken) =>
                    await unitOfWork.UsersRepository.ExistsAsync(userId, cancellationToken))
                .WithMessage("Указанный пользователь не существует.");
        }
    }
}
