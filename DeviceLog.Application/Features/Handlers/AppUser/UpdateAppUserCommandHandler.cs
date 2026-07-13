using DeviceLog.Application.Features.Commands.AppUser;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Errors;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.AppUser
{
    /// <summary>
    /// Command handler responsible for executing the business workflow to update an existing app user profile's properties.
    /// Implements the MediatR <see cref="IRequestHandler{TRequest, TResponse}"/> contract for clean CQRS write separation.
    /// </summary>
    public class UpdateAppUserCommandHandler : IRequestHandler<UpdateAppUserCommand, BaseIdResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateMyProfileCommandHandler"/> class.
        /// </summary>
        /// <param name="unitOfWork">The centralized transaction unit managing underlying infrastructure repositories.</param>
        public UpdateAppUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Handles the incoming app user profile update command packet.
        /// Unpacks flat primitive properties and triggers a high-speed direct remote SQL UPDATE operation.
        /// </summary>
        /// <param name="request">The incoming command contract carrying the updated user fields and tracking identifiers.</param>
        /// <param name="ct">A token to monitor for execution cancellation requests.</param>
        /// <returns>A standardized <see cref="BaseIdResponse"/> containing the modified record tracker identifier on success.</returns>
        public async Task<BaseIdResponse> Handle(UpdateAppUserCommand request, CancellationToken ct)
        {
            var updated = await _unitOfWork.UsersRepository.UpdateFieldsAsync(
               request.Id,
               request.Name,
               request.AppUserId,
               request.IsDeleted,
               ct);

            if (!updated)
                return BaseIdResponse.ValidationError("UserId", ErrorCodes.UserNotFound, "User not found");

            await _unitOfWork.CompleteAsync(ct);
            return BaseIdResponse.Success(request.Id);
        }
    }
}
