using DeviceLog.Domain.Models;

namespace DeviceLog.Application.Interfaces.Repositories
{
    /// <summary>
    /// Defines the repository contract specifically for managing user accounts (<see cref="UserModel"/>).
    /// Inherits basic CRUD operations with a <see cref="Guid"/> as the primary identifier.
    /// </summary>
    public interface IUsersRepository : IBasicCRUD<UserModel, Guid>
    {
    }
}
