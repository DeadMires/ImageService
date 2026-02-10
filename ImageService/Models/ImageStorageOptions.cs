namespace ImageService.Models
{
    public class ImageStorageOptions
    {
        public string RootPath { get; set; } = null!;
        public string OriginalFolder { get; set; } = null!;
        public string[] PreviewFolders { get; set; } = [];
    }
}
