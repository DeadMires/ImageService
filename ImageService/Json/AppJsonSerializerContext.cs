using ImageService.Dtos;
using System.Text.Json.Serialization;

namespace ImageService.Json
{
    [JsonSerializable(typeof(UploadByUrlRequest))]
    [JsonSerializable(typeof(ImageResponseDto))]
    [JsonSerializable(typeof(ErrorResponseDto))]
    internal partial class AppJsonSerializerContext : JsonSerializerContext
    {
    }
}
