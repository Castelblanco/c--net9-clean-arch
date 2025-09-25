using ServerCleanArch.Src.Modules.Users.Domain.Entities;
using ServerCleanArch.Src.Modules.Users.Domain.Repository;

namespace ServerCleanArch.Src.Modules.Users.App.Services;

public class BuildGetById(IUserRepository repository)
{
    public async Task<UserDOM> Execute(string id)
    {
        return await repository.GetById(id);
    }
}