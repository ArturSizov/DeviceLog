using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Errors;
using FluentValidation;

namespace DeviceLog.Application.Validations.Device
{
    /// <summary>
    /// Validates <see cref="DeleteDeviceCommand"/> before execution.
    /// Checks that device ID is valid and exists in the database.
    /// </summary>
    public class DeleteDeviceCommandValidator : AbstractValidator<DeleteDeviceCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteDeviceCommandValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Id)
                .NotEmpty()
                .WithErrorCode(ErrorCodes.DeviceNotFound)
                .WithMessage("Device ID cannot be empty")
                .NotEqual(Guid.Empty)
                .WithErrorCode(ErrorCodes.DeviceNotFound)
                .WithMessage("Invalid device identifier")
                .MustAsync(DeviceMustExistAsync)
                .WithErrorCode(ErrorCodes.DeviceNotFound)
                .WithMessage("Device not found");
        }

        private async Task<bool> DeviceMustExistAsync(Guid id, CancellationToken cancellationToken)
        {
            var device = await _unitOfWork.DevicesRepository.GetByIdAsync(id, cancellationToken);
            return device is not null;
        }
    }
}