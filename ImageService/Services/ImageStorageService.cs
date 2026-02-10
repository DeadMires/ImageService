using ImageService.Exceptions;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;

namespace ImageService.Services
{
    public class ImageStorageService
    {
        private readonly IWebHostEnvironment _env;
        private readonly HttpClient _httpClient;

        public ImageStorageService(IWebHostEnvironment env, HttpClient httpClient)
        {
            _env = env;
            _httpClient = httpClient;
        }

        public async Task<(string contentType, string filePath)> DownloadAndSaveAsync(string url)
        {
            using var response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);

            if (!response.IsSuccessStatusCode)
                throw new ImageDownloadException("Failed to download image");

            var contentType = response.Content.Headers.ContentType?.MediaType;

            if (string.IsNullOrWhiteSpace(contentType) ||
                !ImageConstants.AllowedContentTypes.Contains(contentType))
            {
                throw new UnsupportedImageTypeException();
            }

            await using var networkStream = await response.Content.ReadAsStreamAsync();
            var buffer = new byte[81920];
            long totalRead = 0;

            using var ms = new MemoryStream();
            while (true)
            {
                int read = await networkStream.ReadAsync(buffer);
                if (read == 0) break;

                totalRead += read;
                if (totalRead > ImageConstants.MaxFileSizeBytes)
                    throw new ImageTooLargeException();

                ms.Write(buffer, 0, read);
            }

            ms.Position = 0;

            IImageFormat format;
            try
            {
                using var image = await Image.LoadAsync(ms);
                format = image.Metadata.DecodedImageFormat
                         ?? throw new InvalidOperationException("Unknown image format");
            }
            catch
            {
                throw new InvalidImageException();
            }

            ms.Position = 0;

            var ext = format.FileExtensions.First();
            var fileName = $"{Guid.NewGuid()}.{ext}";
            var imagesRoot = Path.Combine(_env.WebRootPath, "images", "original");
            Directory.CreateDirectory(imagesRoot);

            var filePath = Path.Combine(imagesRoot, fileName);

            await using var fileStream = File.Create(filePath);
            await ms.CopyToAsync(fileStream);

            return (contentType!, filePath);
        }
    }
}
