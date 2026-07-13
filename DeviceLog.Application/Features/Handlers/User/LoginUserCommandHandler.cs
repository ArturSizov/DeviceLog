using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Features.Commands.User;
using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.User
{
    /// <summary>
    /// Handles user authentication by delegating credentials validation and token generation to the identity service.
    /// </summary>
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, BaseResponse<LoginResponse>>
    {
        private readonly IIdentityService _identityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="LoginUserCommandHandler"/> class.
        /// </summary>
        /// <param name="identityService">Identity service for credential validation and JWT generation.</param>
        public LoginUserCommandHandler(IIdentityService identityService)
            => _identityService = identityService;

        /// <summary>
        /// Authenticates user and returns JWT token with roles.
        /// </summary>
        /// <param name="request">Login command with email and password.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Token, user ID and roles on success; validation error on failure.</returns>
        public async Task<BaseResponse<LoginResponse>> Handle(LoginUserCommand request, CancellationToken ct)
            => await _identityService.LoginAsync(request.Email, request.Password);
    }
}