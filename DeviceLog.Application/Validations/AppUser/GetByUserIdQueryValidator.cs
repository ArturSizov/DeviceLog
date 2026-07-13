using DeviceLog.Application.Features.Queries.AppUser;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Errors;
using FluentValidation;

namespace DeviceLog.Application.Validations.AppUser
{
    /// <summary>
    ///  Validates get by user id query payload integrity.
    /// </summary>
    public class GetByUserIdQueryValidator : AbstractValidator<GetUserDevicesQuery>
    {
        public GetByUserIdQueryValidator(IUnitOfWork unitOfWork)
        {
            RuleFor(x => x.UserId)
                .MustAsync(async (id, ct) => await unitOfWork.UsersRepository.ExistsUserAsync(id, ct))
                .WithErrorCode(ErrorCodes.UserNotFound)
                .WithMessage("User not found");
        }
    }
}
