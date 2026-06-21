using System.Text;
using System.Text.Json;

namespace ApiServer.Services;

public class GeminiService(IHttpClientFactory factory, IConfiguration config)
{
    private readonly string _apiKey = config["Gemini:ApiKey"] ?? "";
    private const string BaseUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent";

    public async Task<string> GenerateAsync(string prompt)
    {
        var client = factory.CreateClient();
        var body = new
        {
            contents = new[] { new { parts = new[] { new { text = prompt } } } }
        };
        var resp = await client.PostAsync(
            $"{BaseUrl}?key={_apiKey}",
            new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json"));
        resp.EnsureSuccessStatusCode();
        var json = await JsonDocument.ParseAsync(await resp.Content.ReadAsStreamAsync());
        return json.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString() ?? "";
    }

    public async Task<string> GenerateWithImageAsync(string prompt, string base64Image, string mimeType = "image/jpeg")
    {
        var client = factory.CreateClient();
        var body = new
        {
            contents = new[]
            {
                new
                {
                    parts = new object[]
                    {
                        new { text = prompt },
                        new { inline_data = new { mime_type = mimeType, data = base64Image } }
                    }
                }
            }
        };
        var resp = await client.PostAsync(
            $"{BaseUrl}?key={_apiKey}",
            new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json"));
        resp.EnsureSuccessStatusCode();
        var json = await JsonDocument.ParseAsync(await resp.Content.ReadAsStreamAsync());
        return json.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString() ?? "";
    }
}
