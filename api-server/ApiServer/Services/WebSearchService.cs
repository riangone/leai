namespace ApiServer.Services;

public record SearchExtractResult(string Query, string Summary, string? SupplierName, string? Address, string? Phone, string? Email, string? Website);

public class WebSearchService(GeminiService gemini)
{
    public async Task<SearchExtractResult> SearchAndExtractAsync(string query, string context = "取引先情報")
    {
        var prompt = "以下の企業・取引先について、公開情報から以下の情報を調査してJSONで返してください。\n\n" +
                     $"調査対象: {query}\n調査目的: {context}\n\n" +
                     "返却フォーマット:\n" +
                     "{\"supplierName\": \"正式な企業名またはnull\", \"address\": \"住所またはnull\", " +
                     "\"phone\": \"電話番号またはnull\", \"email\": \"代表メールアドレスまたはnull\", " +
                     "\"website\": \"URLまたはnull\", \"summary\": \"企業の概要説明（2-3文）\"}\n\n" +
                     "JSONのみを返してください。";

        var response = await gemini.GenerateAsync(prompt);

        var start = response.IndexOf('{');
        var end = response.LastIndexOf('}');
        if (start < 0 || end < 0)
            return new SearchExtractResult(query, response, null, null, null, null, null);

        try
        {
            var json = System.Text.Json.JsonDocument.Parse(response[start..(end + 1)]);
            var root = json.RootElement;
            string? GetStr(string key) =>
                root.TryGetProperty(key, out var el) && el.ValueKind != System.Text.Json.JsonValueKind.Null
                    ? el.GetString() : null;

            return new SearchExtractResult(
                query,
                GetStr("summary") ?? "",
                GetStr("supplierName"),
                GetStr("address"),
                GetStr("phone"),
                GetStr("email"),
                GetStr("website")
            );
        }
        catch
        {
            return new SearchExtractResult(query, response, null, null, null, null, null);
        }
    }

    public async Task<string> SearchProductPriceAsync(string productName)
    {
        var prompt = $"「{productName}」の一般的な市場価格・相場を調べて、簡潔に教えてください。\n" +
                     "フォーマット: {\"unitPrice\": 推定単価(円 数値のみ), \"priceRange\": \"価格帯の説明\", \"note\": \"注意事項\"} の形式のJSONのみを返してください。";
        return await gemini.GenerateAsync(prompt);
    }
}
