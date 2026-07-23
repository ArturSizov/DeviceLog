using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Features.Commands.AppUser;
using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Handlers.AppUser
{

    /// <summary>
    /// Handles user registration by delegating to the identity service.
    /// </summary>
    public class RegisterAppUserCommandHandler : IRequestHandler<RegisterAppUserCommand, BaseIdResponse>
    {
        private readonly IIdentityService _identityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="RegisterAppUserCommandHandler"/> class.
        /// </summary>
        /// <param name="identityService">Identity service for account creation operations.</param>
        public RegisterAppUserCommandHandler(IIdentityService identityService)
            => _identityService = identityService;

        /// <summary>
        /// Registers a new user account with the provided credentials.
        /// </summary>
        /// <param name="request">Register command containing email, password, and name.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>New user ID on success; validation error if email already exists.</returns>
        public async Task<BaseIdResponse> Handle(RegisterAppUserCommand request, CancellationToken ct)
            => await _identityService.CreateAccountAsync(request.Email, request.Password, request.Name, request.Role);
        }
}
