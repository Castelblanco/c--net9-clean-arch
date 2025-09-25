using ServerCleanArch.Src.Modules.Users.Domain.Entities;
using ServerCleanArch.Src.Modules.Users.Domain.Repository;

namespace ServerCleanArch.Src.Modules.Users.App.Services;

public class BuildUpdate(IUserRepository repository)
{
    public async Task<UserDOM> Execute(UserDOM user)
    {
        var userFind = await repository.GetById(user.Id);
        userFind.FirstName = user.FirstName;
        userFind.LastName = user.LastName;
        userFind.UpdatedAt = DateTimeOffset.UtcNow;
        return await repository.Update(userFind);
    }
};