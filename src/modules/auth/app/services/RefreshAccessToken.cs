using ServerCleanArch.Src.Modules.Auth.Domain.Entities;
using ServerCleanArch.Src.Modules.Auth.Domain.Repository;
using ServerCleanArch.Src.Modules.Common.Dto.Errors;
using ServerCleanArch.Src.Modules.Common.Interfaces;
using ServerCleanArch.Src.Modules.Users.Domain.Entities;
using ServerCleanArch.Src.Modules.Users.Domain.Repository;

namespace ServerCleanArch.Src.Modules.Auth.App.Services;

public class BuildRefreshAccessToken(
    IUserRepository userRepository,
    IAuthKeysRepository authKeysRepository,
    IJwtTool jwt,
    ICryptoTool crypto
)
{
    public async Task<string> Execute(string userId)
    {
        var user = await userRepository.GetById(userId);

        var authKeys = await authKeysRepository.GetAll(new AuthKeysFDOM
        {
            ResourceId = userId
        });

        var authKey = authKeys[0];
        var privateKeyDecrypted = crypto.Decrypt(authKey.PrivateKey);
        return jwt.GenerateAccess(user, privateKeyDecrypted);
    }
}