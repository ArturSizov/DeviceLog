using DeviceLog.Application.Features.Commands.User;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.User
{
    /// <summary>
    /// Command handler responsible for executing the business workflow to permanently delete a user profile.
    /// Implements the MediatR <see cref="IRequestHandler{TRequest, TResponse}"/> contract for clean CQRS write separation.
    /// </summary>
    public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, BaseIdResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserHandler"/> class.
        /// </summary>
        /// <param name="unitOfWork">The centralized transaction unit managing underlying infrastructure repositories.</param>
        public DeleteUserHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Handles the incoming user deletion command packet.
        /// Executes an immediate direct remote SQL operation, bypassing standard object tracking workflows.
        /// </summary>
        /// <param name="request">The incoming command contract carrying the target user profile identifier tracking Guid.</param>
        /// <param name="ct">A token to monitor for execution cancellation requests.</param>
        /// <returns>A standardized <see cref="BaseIdResponse"/> confirming the transaction completion with the affected entity Guid.</returns>
        public async Task<BaseIdResponse> Handle(DeleteUserCommand request, CancellationToken ct)
        {
            await _unitOfWork.UsersRepository.DeleteAsync(request.Id, ct);

            return BaseIdResponse.Success(request.Id);
        }
    }
}
