using ServerCleanArch.Src.Modules.Users.Domain.Entities;

namespace ServerCleanArch.Src.Modules.Auth.Domain.Entities;

public interface ISessionDOM
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
    public UserDOM User { get; set; }
}

public class SessionDOM : ISessionDOM
{
    public string AccessToken { get; set; } = null!;
    public string RefreshToken { get; set; } = null!;
    public UserDOM User { get; set; }

    public SessionDOM(string accessToken, string refreshToken, UserDOM user)
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
        User = user;
    }
}