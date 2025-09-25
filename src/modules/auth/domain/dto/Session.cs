using ServerCleanArch.Src.Modules.Users.Domain.Dto;

namespace ServerCleanArch.Src.Modules.Auth.Domain.Dto;

public interface ISessionAPI
{
    public string access_token { get; set; }
    public string refresh_token { get; set; }
    public UserAPI user { get; set; }
}

public class SessionAPI : ISessionAPI
{
    public string access_token { get; set; } = null!;
    public string refresh_token { get; set; }
    public UserAPI user { get; set; }

    public SessionAPI(string accessToken, string refreshToken, UserAPI user)
    {
        access_token = accessToken;
        refresh_token = refreshToken;
        this.user = user;
    }
}