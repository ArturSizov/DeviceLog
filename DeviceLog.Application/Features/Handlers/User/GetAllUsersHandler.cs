using DeviceLog.Application.Features.Queries.User;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Application.Mappers;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.DTO.User;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.User
{
    /// <summary>
    /// Query handler responsible for processing the business workflow to compile and retrieve a full list of user profiles.
    /// Implements the MediatR <see cref="IRequestHandler{TRequest, TResponse}"/> contract for clean CQRS read separation.
    /// </summary>
    public class GetAllUsersHandler : IRequestHandler<GetAllUsersQuery, BaseResponse<IEnumerable<UserDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAllUsersHandler"/> class.
        /// </summary>
        /// <param name="unitOfWork">The centralized operational abstraction managing database repositories access.</param>
        public GetAllUsersHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Handles the incoming query request packet.
        /// Fetches all active domain user models from storage and projects them efficiently into data transfer objects.
        /// </summary>
        /// <param name="request">The incoming query contract request message instance.</param>
        /// <param name="ct">A token to monitor for execution cancellation requests.</param>
        /// <returns>A standardized <see cref="BaseResponse{T}"/> wrapping a mapped collection of lightweight <see cref="UserDto"/> payload records.</returns>
        public async Task<BaseResponse<IEnumerable<UserDto>>> Handle(GetAllUsersQuery request, CancellationToken ct)
        {
            var users = await _unitOfWork.UsersRepository.ReadAllAsync(ct);

            var userDtos = users.Select(d => d.ToDto());

            return BaseResponse<IEnumerable<UserDto>>.Success(userDtos);
        }
    }
}
