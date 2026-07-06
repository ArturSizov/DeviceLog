using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Features.Commands.User;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.User
{
    /// <summary>
    /// Command handler responsible for executing the business workflow to provision and register a new user profile record.
    /// Implements the MediatR <see cref="IRequestHandler{TRequest, TResponse}"/> contract for clean CQRS write separation.
    /// </summary>
    public class CreateUserHandler : IRequestHandler<CreateUserCommand, BaseIdResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateUserHandler"/> class.
        /// </summary>
        /// <param name="unitOfWork">The centralized transaction unit managing underlying infrastructure repositories.</param>
        public CreateUserHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Handles the incoming user creation command packet.
        /// Verifies core identity uniqueness and commits the new profile asset to persistent storage atomically.
        /// </summary>
        /// <param name="request">The incoming command contract carrying the new user properties and app identity mapping identifier.</param>
        /// <param name="ct">A token to monitor for execution cancellation requests.</param>
        /// <returns>A standardized <see cref="BaseIdResponse"/> containing the newly allocated internal profile tracking identifier on success.</returns>
        public async Task<BaseIdResponse> Handle(CreateUserCommand request, CancellationToken ct)
        {
            var existingUser = await _unitOfWork.UsersRepository.GetByAppUserIdAsync(request.AppUserId, ct);

            if (existingUser != null)
            {
                return BaseIdResponse.Failure("User with this app user id already exists.");
            }

            var newUserId = await _unitOfWork.UsersRepository.CreateAsync(request.Name, request.AppUserId, ct);

            if (!await _unitOfWork.CompleteAsync(ct))
                return BaseIdResponse.Failure("Failed to persist the user record to the database.");

            return BaseIdResponse.Success(newUserId);
        }
    }
}
