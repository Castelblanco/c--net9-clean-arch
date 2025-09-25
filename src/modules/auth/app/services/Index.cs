using ServerCleanArch.Src.Modules.Auth.Domain.Entities;
using ServerCleanArch.Src.Modules.Auth.Domain.Repository;
using ServerCleanArch.Src.Modules.Common.Interfaces;
using ServerCleanArch.Src.Modules.Users.Domain.Repository;

namespace ServerCleanArch.Src.Modules.Auth.App.Services;

public class AuthServices(
    IUserRepository userRepository,
    IAuthKeysRepository authKeysRepository,
    IJwtTool jwt,
    IHashingTool hashing,
    ICryptoTool crypto
)
{
    public Func<string, string, Task<SessionDOM>> Login = new BuildLogin(
        userRepository,
        authKeysRepository,
        jwt,
        hashing,
        crypto
    ).Execute;

    public Func<string, Task<string>> RefreshAccessToken = new BuildRefreshAccessToken(
        userRepository,
        authKeysRepository,
        jwt,
        crypto
    ).Execute;
}