using ImageService.Data;
using ImageService.Dtos;
using ImageService.Exceptions;
using ImageService.Models;
using ImageService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ImageService.Controllers;

[ApiController]
[Route("api/images")]
public class ImagesController(ImageDbContext db, ImageStorageService storage, ImageResizeService resize, IWebHostEnvironment env) : ControllerBase
{
    private readonly ImageDbContext _db = db;
    private readonly ImageStorageService _storage = storage;
    private readonly ImageResizeService _resize = resize;
    private readonly IWebHostEnvironment _env = env;

    [HttpPost("upload-by-url")]
    public async Task<IActionResult> UploadByUrl([FromBody] UploadByUrlRequest request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Url))
            return BadRequest(new ErrorResponseDto { Error = "Url is required" });

        if (!Uri.TryCreate(request.Url, UriKind.Absolute, out var uri) ||
        (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            return BadRequest(new ErrorResponseDto
            {
                Error = "Invalid URL format"
            });
        }

        try
        {
            var (contentType, filePath) = await _storage.DownloadAndSaveAsync(request.Url);

            var entity = new ImageEntity
            {
                Id = Guid.NewGuid(),
                ContentType = contentType,
                OriginalFileName = Path.GetFileName(filePath),
                OriginalPath = filePath,
                CreatedAt = DateTime.UtcNow
            };

            _db.Images.Add(entity);
            await _db.SaveChangesAsync();

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var publicUrl = $"{baseUrl}/images/original/{entity.OriginalFileName}";

            await _resize.CreatePreviewsAsync(entity.OriginalPath, entity.OriginalFileName);

            return Ok(new ImageResponseDto { Id = entity.Id, Url = publicUrl });
        }
        catch (UnsupportedImageTypeException ex)
        {
            return StatusCode(415, new ErrorResponseDto { Error = ex.Message });
        }
        catch (ImageTooLargeException ex)
        {
            return StatusCode(413, new ErrorResponseDto { Error = ex.Message });
        }
        catch (InvalidImageException ex)
        {
            return UnprocessableEntity(new ErrorResponseDto { Error = ex.Message });
        }
        catch (ImageDownloadException ex)
        {
            return BadRequest(new ErrorResponseDto { Error = ex.Message });
        }
    }

    [HttpGet("get-url/{id:guid}")]
    public async Task<IActionResult> GetOriginalUrl(Guid id)
    {
        var image = await _db.Images.FirstOrDefaultAsync(x => x.Id == id);

        if (image == null)
        {
            return NotFound(new ErrorResponseDto
            {
                Error = "Image not found"
            });
        }

        if (!System.IO.File.Exists(image.OriginalPath))
        {
            return StatusCode(410, new ErrorResponseDto
            {
                Error = "Original file missing on disk"
            });
        }

        var fileName = Path.GetFileName(image.OriginalPath);
        var url = $"{Request.Scheme}://{Request.Host}/images/original/{fileName}";

        return Ok(new
        {
            url
        });
    }

    [HttpGet("get-url/{id:guid}/size/{size:int}")]
    public async Task<IActionResult> GetPreviewUrl(Guid id, int size)
    {
        if (size != 100 && size != 300)
        {
            return BadRequest(new ErrorResponseDto
            {
                Error = "Size must be 100 or 300"
            });
        }

        var image = await _db.Images.FirstOrDefaultAsync(x => x.Id == id);

        if (image == null)
        {
            return NotFound(new ErrorResponseDto
            {
                Error = "Image not found"
            });
        }

        var fileName = Path.GetFileName(image.OriginalPath);
        var previewPath = Path.Combine(
            _env.WebRootPath,
            "images",
            $"{size}x{size}",
            fileName
        );

        if (!System.IO.File.Exists(previewPath))
        {
            return StatusCode(410, new ErrorResponseDto
            {
                Error = "Preview file missing on disk"
            });
        }

        var url = $"{Request.Scheme}://{Request.Host}/images/{size}x{size}/{fileName}";

        return Ok(new
        {
            url
        });
    }

    [HttpDelete("remove/{id:guid}")]
    public async Task<IActionResult> Remove(Guid id)
    {
        var image = await _db.Images.FirstOrDefaultAsync(x => x.Id == id);

        if (image == null)
        {
            return NotFound(new ErrorResponseDto
            {
                Error = "Image not found"
            });
        }

        var fileName = Path.GetFileName(image.OriginalPath);

        var originalPath = image.OriginalPath;

        var preview100Path = Path.Combine(_env.WebRootPath, "images", "100x100", fileName);
        var preview300Path = Path.Combine(_env.WebRootPath, "images", "300x300", fileName);

        try
        {
            if (System.IO.File.Exists(originalPath))
                System.IO.File.Delete(originalPath);

            if (System.IO.File.Exists(preview100Path))
                System.IO.File.Delete(preview100Path);

            if (System.IO.File.Exists(preview300Path))
                System.IO.File.Delete(preview300Path);

            _db.Images.Remove(image);
            await _db.SaveChangesAsync();

            return Ok();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponseDto
            {
                Error = $"Failed to remove image: {ex.Message}"
            });
        }
    }
}