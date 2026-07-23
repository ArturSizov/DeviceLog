using DeviceLog.Application.Features.Commands.AppUser;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Errors;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.AppUser
{
    /// <summary>
    /// Handles the <see cref="UpdateUserPollingIntervalCommand"/> by updating the user's polling interval.
    /// Implements the MediatR <see cref="IRequestHandler{TRequest, TResponse}"/> contract for clean CQRS write separation.
    /// </summary>
    public class UpdateUserPollingIntervalCommandHandler : IRequestHandler<UpdateUserPollingIntervalCommand, BaseIdResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUserPollingIntervalCommandHandler"/> class.
        /// </summary>
        /// <param name="unitOfWork">The centralized transaction unit managing underlying infrastructure repositories.</param>
        public UpdateUserPollingIntervalCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseIdResponse> Handle(UpdateUserPollingIntervalCommand request, CancellationToken ct)
        {
            var updated = await _unitOfWork.UsersRepository.UpdateFieldPollingIntervalAsync(
               request.UserId, request.Seconds, ct);

            if (!updated)
                return BaseIdResponse.ValidationError("UserId", ErrorCodes.UserNotFound, "User not found");

            await _unitOfWork.CompleteAsync(ct);
            return BaseIdResponse.Success(request.UserId);
        }
    }
}
