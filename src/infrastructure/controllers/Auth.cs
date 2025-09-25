using Microsoft.AspNetCore.Mvc;
using ServerCleanArch.Src.Modules.Auth.App.Mappers;
using ServerCleanArch.Src.Modules.Auth.App.Services;
using ServerCleanArch.Src.Modules.Auth.Domain.Dto;
using ServerCleanArch.Src.Modules.Users.Domain.Entities;

namespace ServerCleanArch.Src.Infrastructure.Controllers;

public record UserLogin(string email, string password);
public record UserRefreshAccessToken(string userId);

[ApiController]
[Route("/v1/auth")]
public class AuthControllers : ControllerBase
{
    private readonly AuthServices _services;
    private readonly SessionMappers _sessionMappers = new SessionMappers();

    public AuthControllers(AuthServices services)
    {
        _services = services;
    }

    [HttpPost("login")]
    public async Task<ResponseAPI<SessionAPI>> Login([FromBody] UserLogin login)
    {
        var session = await _services.Login(login.email, login.password);
        return new ResponseAPI<SessionAPI>(_sessionMappers.DomToApi(session));
    }

    [HttpPost("refresh-access-token")]
    public async Task<ActionResult<ResponseAPI<string>>> RefreshAccessToken()
    {
        if (HttpContext.Items.TryGetValue("user", out var data) && data is UserDOM user)
        {
            var accessToken = await _services.RefreshAccessToken(user.Id);
            return new ResponseAPI<string>(accessToken);
        }

        return Unauthorized();
    }
}