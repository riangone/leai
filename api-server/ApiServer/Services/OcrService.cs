using System.Text.Json;

namespace ApiServer.Services;

public record OcrResult(
    string? OrderNo,
    string? OrderDate,
    string? SupplierCode,
    string? SupplierName,
    string? ItemName,
    int? Quantity,
    decimal? UnitPrice,
    decimal? TotalAmount,
    string? Remarks,
    string RawText
);

public class OcrService(GeminiService gemini)
{
    public async Task<OcrResult> ExtractFromImageAsync(string base64Image, string mimeType = "image/jpeg")
    {
        var prompt = """
            以下の伝票・請求書・納品書の画像を分析し、フォーム入力に必要な情報をJSONで返してください。
            存在しない項目はnullにしてください。金額は数値のみ（カンマ・円記号なし）で返してください。

            返却フォーマット:
            {
              "orderNo": "発注番号またはnull",
              "orderDate": "YYYY-MM-DD形式またはnull",
              "supplierCode": "取引先コードまたはnull",
              "supplierName": "取引先名またはnull",
              "itemName": "品目名またはnull",
              "quantity": 数量(整数)またはnull,
              "unitPrice": 単価(数値)またはnull,
              "totalAmount": 合計金額(数値)またはnull,
              "remarks": "備考またはnull",
              "rawText": "画像から読み取った全テキスト"
            }

            JSONのみを返し、説明文は不要です。
            """;

        var responseText = await gemini.GenerateWithImageAsync(prompt, base64Image, mimeType);

        // JSON部分を抽出
        var start = responseText.IndexOf('{');
        var end = responseText.LastIndexOf('}');
        if (start < 0 || end < 0)
            return new OcrResult(null, null, null, null, null, null, null, null, null, responseText);

        var jsonStr = responseText[start..(end + 1)];
        var doc = JsonDocument.Parse(jsonStr);
        var root = doc.RootElement;

        T? Get<T>(string key) where T : struct
        {
            if (root.TryGetProperty(key, out var el) && el.ValueKind != JsonValueKind.Null)
            {
                try { return el.Deserialize<T>(); } catch { return null; }
            }
            return null;
        }

        string? GetStr(string key) =>
            root.TryGetProperty(key, out var el) && el.ValueKind != JsonValueKind.Null
                ? el.GetString() : null;

        return new OcrResult(
            GetStr("orderNo"),
            GetStr("orderDate"),
            GetStr("supplierCode"),
            GetStr("supplierName"),
            GetStr("itemName"),
            Get<int>("quantity"),
            Get<decimal>("unitPrice"),
            Get<decimal>("totalAmount"),
            GetStr("remarks"),
            GetStr("rawText") ?? ""
        );
    }
}
