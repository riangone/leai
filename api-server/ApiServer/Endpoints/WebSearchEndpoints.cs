using ApiServer.Services;

namespace ApiServer.Endpoints;

public static class WebSearchEndpoints
{
    public static void MapWebSearchEndpoints(this WebApplication app)
    {
        var grp = app.MapGroup("/api/search").WithTags("Web Search");

        grp.MapGet("/supplier", async (WebSearchService svc, string q) =>
        {
            if (string.IsNullOrWhiteSpace(q))
                return Results.BadRequest("q parameter required");
            var result = await svc.SearchAndExtractAsync(q, "取引先情報をフォームに入力するため");
            return Results.Ok(result);
        });

        grp.MapGet("/product-price", async (WebSearchService svc, string q) =>
        {
            if (string.IsNullOrWhiteSpace(q))
                return Results.BadRequest("q parameter required");
            var result = await svc.SearchProductPriceAsync(q);
            return Results.Ok(new { query = q, result });
        });
    }
}
