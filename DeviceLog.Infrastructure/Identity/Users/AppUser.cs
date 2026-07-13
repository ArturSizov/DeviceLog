using DeviceLog.Infrastructure.Identity.Supply;
using Microsoft.AspNetCore.Identity;

namespace DeviceLog.Infrastructure.Identity.Users
{
    /// <summary>
    /// App user
    /// </summary>
    public class AppUser : IdentityUser<Guid>
    {
        public UserEntity? UserEntity { get; set; }

        public ICollection<AppUserRole> UserRoles { get; set; } = [];
    }
}
