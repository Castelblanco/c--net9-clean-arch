using ServerCleanArch.Src.Modules.Auth.Domain.Entities;
using ServerCleanArch.Src.Modules.Common.Interfaces;

namespace ServerCleanArch.Src.Modules.Auth.Domain.Repository;

public interface IAuthKeysRepository : IReadOperations<AuthKeysDOM, AuthKeysFDOM>, IWriteOperations<AuthKeysDOM>
{

}