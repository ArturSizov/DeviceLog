using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Application.Properties;
using FluentValidation;

namespace DeviceLog.Application.Validations.Device
{
    /// <summary>
    /// Validator responsible for enforcing structural and business state constraints before a device is deleted.
    /// Automatically queries the database to confirm the target device exists.
    /// </summary>
    public class DeleteDeviceCommandValidator : AbstractValidator<DeleteDeviceCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteDeviceCommandValidator"/> class.
        /// Injects the data access abstraction layer for state verification rules.
        /// </summary>
        /// <param name="unitOfWork">The centralized transaction unit managing repositories.</param>
        public DeleteDeviceCommandValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            // Enforce that the incoming tracker identifier is valid and active
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage(Resource.DeviceIdentifierCannotBeEmpty)
                .NotEqual(Guid.Empty)
                .WithMessage(Resource.ProvidedDeviceTrackerMustBeValidUniqueIdentifier)
                .MustAsync(DeviceMustExistAsync)
                .WithMessage(Resource.DeviceNotFound);
        }

        /// <summary>
        /// Asynchronous business lookup rule verifying whether the device entity exists within the persistence layer.
        /// </summary>
        /// <param name="id">The identification Guid of the network device to search for.</param>
        /// <param name="cancellationToken">A token to monitor for operation cancellation requests.</param>
        /// <returns><see langword="true"/> if the device is found in the database; otherwise, <see langword="false"/>.</returns>
        private async Task<bool> DeviceMustExistAsync(Guid id, CancellationToken cancellationToken)
        {
            // Query your repository to verify asset record existence
            var device = await _unitOfWork.DevicesRepository.GetByIdAsync(id, cancellationToken);

            return device is not null;
        }
    }
}
