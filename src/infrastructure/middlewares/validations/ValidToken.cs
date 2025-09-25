
using ServerCleanArch.Src.Infrastructure.Tools;
using ServerCleanArch.Src.Modules.Auth.Domain.Repository;
using ServerCleanArch.Src.Modules.Auth.Domain.Entities;
using ServerCleanArch.Src.Modules.Common.Interfaces;
using ServerCleanArch.Src.Modules.Users.Domain.Entities;
using ServerCleanArch.Src.Modules.Common.Dto.Errors;

namespace ServerCleanArch.Src.Infrastructure.Middlewaares.Validations;

public class ValidToken : IMiddleware
{
    private readonly IJwtTool _jwt = new Jwt();
    private readonly IAuthKeysRepository authKeysRepository = new AuthKeysMongoRepository();
    private readonly List<string> _excludeRoutes = new List<string> {
        "/v1/auth/login",
        "/",
        "/health",
        "/readiness"
    };

    public async Task InvokeAsync(HttpContext ctx, RequestDelegate next)
    {
        try
        {
            var isExplude = _excludeRoutes.FirstOrDefault(r => r == ctx.Request.Path.ToString());
            if (isExplude != null)
            {
                await next(ctx);
                return;
            }
            var token = ctx.Request.Headers["Authorization"].FirstOrDefault();

            if (token == null)
            {
                var error = new ErrorBadRequest("Token is required");
                ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await ctx.Response.WriteAsJsonAsync(new ErrorApi(error.Message, error.Code));
                return;
            }
            var user = _jwt.Decode<UserDOM>(token);

            // Ideally, the public key should be stored in a cache.
            var authKeys = await authKeysRepository.GetAll(new AuthKeysFDOM
            {
                ResourceId = user.Id,
            });

            ctx.Items["user"] = _jwt.Validate<UserDOM>(token, authKeys[0].PublicKey);
            await next(ctx);
        }
        catch (ErrorBadRequest err)
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await ctx.Response.WriteAsJsonAsync(new ErrorApi(err.Message, err.Code));
            return;
        }
    }
}