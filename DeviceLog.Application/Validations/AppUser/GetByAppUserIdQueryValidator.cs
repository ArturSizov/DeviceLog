using DeviceLog.Application.Features.Queries.User;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Errors;
using FluentValidation;

namespace DeviceLog.Application.Validations.AppUser
{
    /// <summary>
    ///  Validates get by app user id query payload integrity.
    /// </summary>
    public class GetByAppUserIdQueryValidator : AbstractValidator<GetByAppUserIdQuery>
    {
        public GetByAppUserIdQueryValidator(IUnitOfWork unitOfWork)
        {
            RuleFor(x => x.AppUserId)
                .MustAsync(async (id, ct) => await unitOfWork.UsersRepository.ExistsAppUserAsync(id, ct))
                .WithErrorCode(ErrorCodes.UserNotFound)
                .WithMessage("User not found");
        }
    }
}
