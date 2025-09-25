using Microsoft.AspNetCore.Mvc;
using ServerCleanArch.Src.Infrastructure.Tools;

namespace ServerCleanArch.Src.Infrastructure.Controllers;

class Health
{
    public string name { get; } = "ServerCleanArch";
    public string env { get; } = Env.Get("DOTNET_ENVIRONMENT");
    public string version { get; } = "1.0.0";
}

[ApiController]
public class HealthControllers : ControllerBase
{
    [HttpGet("/")]
    public OkObjectResult Get() => Ok(new Health());

    [HttpGet("/health")]
    public OkObjectResult Health() => Ok(new Health());

    [HttpGet("/readiness")]
    public OkObjectResult readiness() => Ok(new Health());

}