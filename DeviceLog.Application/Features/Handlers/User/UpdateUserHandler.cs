using DeviceLog.Application.Features.Commands.User;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.User
{
    /// <summary>
    /// Command handler responsible for executing the business workflow to update an existing user profile's properties.
    /// Implements the MediatR <see cref="IRequestHandler{TRequest, TResponse}"/> contract for clean CQRS write separation.
    /// </summary>
    public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, BaseIdResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUserHandler"/> class.
        /// </summary>
        /// <param name="unitOfWork">The centralized transaction unit managing underlying infrastructure repositories.</param>
        public UpdateUserHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Handles the incoming user profile update command packet.
        /// Unpacks flat primitive properties and triggers a high-speed direct remote SQL UPDATE operation.
        /// </summary>
        /// <param name="request">The incoming command contract carrying the updated user fields and tracking identifiers.</param>
        /// <param name="ct">A token to monitor for execution cancellation requests.</param>
        /// <returns>A standardized <see cref="BaseIdResponse"/> containing the modified record tracker identifier on success.</returns>
        public async Task<BaseIdResponse> Handle(UpdateUserCommand request, CancellationToken ct)
        {
            var isUpdated = await _unitOfWork.UsersRepository.UpdateFieldsAsync(
                request.Id,
                request.Name,
                request.AppUserId,
                request.IsDeleted,
                ct);

            // Handle unexpected persistence tier performance or concurrent modification blocks
            if (!isUpdated)
                return BaseIdResponse.Failure("Failed to update. The user was not found or has been removed.");

            return BaseIdResponse.Success(request.Id);
        }
    }
}
