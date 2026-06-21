using ApiServer.Services;

namespace ApiServer.Endpoints;

public static class OcrEndpoints
{
    public static void MapOcrEndpoints(this WebApplication app)
    {
        var grp = app.MapGroup("/api/ocr").WithTags("OCR");

        grp.MapPost("/extract", async (OcrService ocr, HttpRequest req) =>
        {
            if (!req.HasFormContentType)
                return Results.BadRequest("multipart/form-data required");

            var form = await req.ReadFormAsync();
            var file = form.Files.FirstOrDefault();
            if (file is null)
                return Results.BadRequest("No file uploaded");

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            var base64 = Convert.ToBase64String(ms.ToArray());
            var mimeType = file.ContentType ?? "image/jpeg";

            var result = await ocr.ExtractFromImageAsync(base64, mimeType);
            return Results.Ok(result);
        });

        grp.MapPost("/extract-base64", async (OcrService ocr, OcrBase64Request req) =>
        {
            var result = await ocr.ExtractFromImageAsync(req.Base64Image, req.MimeType ?? "image/jpeg");
            return Results.Ok(result);
        });
    }
}

public record OcrBase64Request(string Base64Image, string? MimeType);
