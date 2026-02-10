namespace ImageService.Models
{
    public class ImageEntity
    {
        public Guid Id { get; set; }

        public string OriginalFileName { get; set; } = null!;
        public string ContentType { get; set; } = null!;

        public string OriginalPath { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}