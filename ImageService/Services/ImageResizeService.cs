using Microsoft.Extensions.Options;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using ImageService.Models;

namespace ImageService.Services;

public class ImageResizeService
{
    private readonly IWebHostEnvironment _env;
    private readonly ImageStorageOptions _options;

    public ImageResizeService(IWebHostEnvironment env, IOptions<ImageStorageOptions> options)
    {
        _env = env;
        _options = options.Value;
    }

    public async Task CreatePreviewsAsync(string originalFilePath, string fileNameWithoutFolders)
    {
        using var image = await Image.LoadAsync(originalFilePath);

        foreach (var size in ImageConstants.AllowedPreviewSizes)
        {
            var folder = $"{size}x{size}";
            var outDir = Path.Combine(_env.WebRootPath, _options.RootPath, folder);
            Directory.CreateDirectory(outDir);

            var outPath = Path.Combine(outDir, fileNameWithoutFolders);

            using var clone = image.Clone(ctx =>
            {
                ctx.Resize(new ResizeOptions
                {
                    Size = new Size(size, size),
                    Mode = ResizeMode.Crop,
                    Position = AnchorPositionMode.Center
                });
            });

            await clone.SaveAsync(outPath);
        }
    }
}