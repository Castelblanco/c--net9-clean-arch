using ServerCleanArch.Src.Modules.Users.Domain.Entities;
using ServerCleanArch.Src.Modules.Users.Domain.Repository;

namespace ServerCleanArch.Src.Modules.Users.App.Services;

public class BuildCount(IUserRepository repository)
{
    public async Task<long> Execute(UserFDOM filters)
    {
        return await repository.Count(filters);
    }
}