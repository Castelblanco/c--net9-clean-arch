using ServerCleanArch.Src.Modules.Users.Domain.Entities;
using ServerCleanArch.Src.Modules.Users.Domain.Repository;

namespace ServerCleanArch.Src.Modules.Users.App.Services;

public class BuildGetAll(IUserRepository repository)
{
    public async Task<List<UserDOM>> Execute(UserFDOM filters)
    {
        return await repository.GetAll(filters);
    }
}