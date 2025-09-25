using ServerCleanArch.Src.Modules.Common.Interfaces;
using ServerCleanArch.Src.Modules.Users.Domain.Entities;

namespace ServerCleanArch.Src.Modules.Users.Domain.Repository;

public interface IUserRepository : IReadOperations<UserDOM, UserFDOM>, IWriteOperations<UserDOM>
{

}