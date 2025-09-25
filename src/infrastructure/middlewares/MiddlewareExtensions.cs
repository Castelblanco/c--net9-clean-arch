using ServerCleanArch.Src.Infrastructure.Middlewaares.Validations;

public static class MiddlewareExtensions
{
    public static IServiceCollection AddMiddlewares(this IServiceCollection services)
    {
        services.AddTransient<ValidToken>();
        return services;
    }

    public static IApplicationBuilder UseMiddlewares(this IApplicationBuilder app)
    {
        app.UseMiddleware<ValidToken>();
        return app;
    }
}