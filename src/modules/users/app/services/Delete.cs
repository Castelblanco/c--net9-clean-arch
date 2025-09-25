using ServerCleanArch.Src.Modules.Users.Domain.Repository;

namespace ServerCleanArch.Src.Modules.Users.App.Services;

public class BuildDelete(IUserRepository repository)
{
    public async Task Execute(string id)
    {
        var user = await repository.GetById(id);
        user.DeletedAt = DateTimeOffset.UtcNow;
        await repository.Update(user);
    }
}