using ServerCleanArch.Src.Modules.Common.Interfaces;
using ServerCleanArch.Src.Modules.Users.Domain.Entities;
using ServerCleanArch.Src.Modules.Users.Domain.Repository;

namespace ServerCleanArch.Src.Modules.Users.App.Services;

public class BuildCreate(IUserRepository repository, IHashingTool hashing)
{
    public async Task<UserDOM> Execute(UserDOM user)
    {
        user.Password = hashing.Hash(user.Password);
        return await repository.Create(user);
    }
}