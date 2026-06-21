using Microsoft.EntityFrameworkCore;
using ApiServer.Data;
using ApiServer.Services;
using ApiServer.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddCors(opt => opt.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var legacyDbPath = builder.Configuration["LegacyDbPath"]
    ?? Path.Combine("..", "..", "legacy-system", "LegacyApp", "legacy.db");

builder.Services.AddDbContext<LegacyReadDbContext>(opt =>
    opt.UseSqlite($"Data Source={legacyDbPath}"));

builder.Services.AddHttpClient();
builder.Services.AddScoped<GeminiService>();
builder.Services.AddScoped<OcrService>();
builder.Services.AddScoped<WebSearchService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors();

app.MapDbExploreEndpoints();
app.MapOcrEndpoints();
app.MapWebSearchEndpoints();

app.MapGet("/", () => Results.Ok(new { service = "LeAI API Server", version = "1.0" }));

app.Run();
