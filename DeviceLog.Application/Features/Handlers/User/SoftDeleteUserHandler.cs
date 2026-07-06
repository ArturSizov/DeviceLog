using DeviceLog.Application.Features.Commands.User;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.User
{
    /// <summary>
    /// Command handler responsible for executing the business workflow to soft-delete (archive) a user profile.
    /// Implements the MediatR <see cref="IRequestHandler{TRequest, TResponse}"/> contract for clean CQRS write separation.
    /// </summary>
    public class SoftDeleteUserHandler : IRequestHandler<SoftDeleteCommand, BaseIdResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="SoftDeleteUserHandler"/> class.
        /// </summary>
        /// <param name="unitOfWork">The centralized transaction unit managing underlying infrastructure repositories.</param>
        public SoftDeleteUserHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Handles the incoming soft-delete command packet.
        /// Flags the target user record as archived within a single direct remote database update round-trip.
        /// </summary>
        /// <param name="request">The incoming command contract carrying the target user profile identifier tracking Guid.</param>
        /// <param name="ct">A token to monitor for execution cancellation requests.</param>
        /// <returns>A standardized <see cref="BaseIdResponse"/> confirming the transaction completion with the affected entity Guid.</returns>
        public async Task<BaseIdResponse> Handle(SoftDeleteCommand request, CancellationToken ct)
        {
            await _unitOfWork.UsersRepository.SoftDeleteAsync(request.Id, ct);

            return BaseIdResponse.Success(request.Id);
        }
    }
}
