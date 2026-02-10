using ImageService.Data;
using ImageService.Json;
using ImageService.Models;
using ImageService.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
});


builder.Services.AddDbContext<ImageDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.Configure<ImageStorageOptions>(
    builder.Configuration.GetSection("ImageStorage"));

builder.Services.AddHttpClient<ImageStorageService>();
builder.Services.AddScoped<ImageResizeService>();

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseStaticFiles();

app.MapControllers();

app.MapGet("/health", () => Results.Text("ok")); // Проверка


app.MapGet("/_routes", (IEnumerable<EndpointDataSource> sources) =>
{
    var lines = sources.SelectMany(s => s.Endpoints)
        .Select(e =>
        {
            var method = e.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods?.FirstOrDefault() ?? "ANY";
            var route = (e as RouteEndpoint)?.RoutePattern?.RawText ?? e.DisplayName ?? "(no name)";
            return $"{method} {route}";
        });

    return Results.Text(string.Join("\n", lines));
}); // Запрос вывода всех рутов

app.Run();