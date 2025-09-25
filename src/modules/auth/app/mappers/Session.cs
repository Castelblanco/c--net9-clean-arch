using ServerCleanArch.Src.Modules.Auth.Domain.Dto;
using ServerCleanArch.Src.Modules.Auth.Domain.Entities;
using ServerCleanArch.Src.Modules.Common.Interfaces;
using ServerCleanArch.Src.Modules.Users.App.Mappers;

namespace ServerCleanArch.Src.Modules.Auth.App.Mappers;

public class SessionMappers : IMappers<SessionDOM, SessionAPI>
{
    private readonly UserMappers _userMappers = new UserMappers();

    public SessionDOM ApiToDom(SessionAPI item)
    {
        throw new NotImplementedException();
    }

    public SessionAPI DomToApi(SessionDOM item)
    {
        return new SessionAPI(item.AccessToken, item.RefreshToken, _userMappers.DomToApi(item.User));
    }
}