namespace ImageService.Services
{
    public static class ImageConstants
    {
        public const long MaxFileSizeBytes = 5 * 1024 * 1024;

        public static readonly int[] AllowedPreviewSizes = [100, 300];

        public static readonly string[] AllowedContentTypes =
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };
    }
}
