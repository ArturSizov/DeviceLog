using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Contracts.Contracts.Response;
using MediatR;

namespace DeviceLog.Application.Features.Commands.AppUser
{
    /// <summary>
    /// Command to register a new user. Role defaults to "User".
    /// </summary>
    /// <param name="Email">User email for authentication.</param>
    /// <param name="Password">User password.</param>
    /// <param name="Name">Display name.</param>
    public record RegisterAppUserCommand(string Email, string Password, string Name) : IRequest<BaseIdResponse>, IContainsPassword
    {
        /// <summary>
        /// Security role to assign. Default: "User". Admin can set to "Admin".
        /// </summary>
        public string Role { get; init; } = "User";
    }
}