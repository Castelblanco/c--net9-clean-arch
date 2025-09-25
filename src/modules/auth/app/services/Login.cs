using ServerCleanArch.Src.Modules.Auth.Domain.Entities;
using ServerCleanArch.Src.Modules.Auth.Domain.Repository;
using ServerCleanArch.Src.Modules.Common.Dto.Errors;
using ServerCleanArch.Src.Modules.Common.Interfaces;
using ServerCleanArch.Src.Modules.Users.Domain.Entities;
using ServerCleanArch.Src.Modules.Users.Domain.Repository;

namespace ServerCleanArch.Src.Modules.Auth.App.Services;

public class BuildLogin(
    IUserRepository userRepository,
    IAuthKeysRepository authKeysRepository,
    IJwtTool jwt,
    IHashingTool hashing,
    ICryptoTool crypto
)
{
    public async Task<SessionDOM> Execute(string email, string password)
    {
        var userFind = await userRepository.GetAll(new UserFDOM
        {
            Email = email
        });

        if (userFind.Count == 0) throw new ErrorResourceNotFound($"User with email {email}, not exist");

        var user = userFind[0];
        var passwordCheck = hashing.Verify(password, user.Password);
        if (!passwordCheck) throw new ErrorBadRequest("Incorrect password");

        var authKeys = await authKeysRepository.GetAll(new AuthKeysFDOM
        {
            ResourceId = user.Id,
        });

        AuthKeysDOM authKey;
        if (authKeys.Count == 0)
        {
            var newKeys = crypto.CreatePublicAndPrivateKeyPem();
            authKey = new AuthKeysDOM
            {
                ResourceId = user.Id,
                PrivateKey = crypto.Encrypt(newKeys.privateKey),
                PublicKey = newKeys.publicKey
            };
            await authKeysRepository.Create(authKey);
        }
        else
        {
            authKey = authKeys[0];
        }
        var privateKeyDecrypted = crypto.Decrypt(authKey.PrivateKey);
        var accessToken = jwt.GenerateAccess(user, privateKeyDecrypted);
        var refreshToken = jwt.GenerateRefresh(user, privateKeyDecrypted);

        return new SessionDOM(accessToken, refreshToken, user);
    }
}