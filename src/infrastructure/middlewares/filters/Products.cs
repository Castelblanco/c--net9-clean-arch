using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;

namespace ServerCleanArch.Src.Infrastructure.Middlewaares.Filters;

public class FiltersProducts : ActionFilterAttribute
{

    private readonly Dictionary<string, string> _apiToDomMap = new()
    {
        {"name", "Name"},
        {"price", "Price"},
    };

    public override void OnActionExecuting(ActionExecutingContext ctx)
    {
        var queries = new Dictionary<string, StringValues>();

        foreach (var kvp in ctx.HttpContext.Request.Query)
        {
            if (_apiToDomMap.TryGetValue(kvp.Key, out var mapKey))
            {
                queries[mapKey] = kvp.Value;
            }
        }
        ctx.HttpContext.Request.QueryString = QueryString.Create(queries);
    }
}