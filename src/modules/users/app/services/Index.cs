using ServerCleanArch.Src.Modules.Common.Interfaces;
using ServerCleanArch.Src.Modules.Users.Domain.Entities;
using ServerCleanArch.Src.Modules.Users.Domain.Repository;

namespace ServerCleanArch.Src.Modules.Users.App.Services;

public class UserServices(IUserRepository repository, IHashingTool hashing)
{
    public Func<UserFDOM, Task<long>> Count = new BuildCount(repository).Execute;
    public Func<UserFDOM, Task<List<UserDOM>>> GetAll = new BuildGetAll(repository).Execute;
    public Func<string, Task<UserDOM>> GetById = new BuildGetById(repository).Execute;
    public Func<UserDOM, Task<UserDOM>> Create = new BuildCreate(repository, hashing).Execute;
    public Func<UserDOM, Task<UserDOM>> Update = new BuildUpdate(repository).Execute;
    public Func<string, Task> Delete = new BuildDelete(repository).Execute;
}