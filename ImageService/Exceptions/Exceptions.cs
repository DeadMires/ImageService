namespace ImageService.Exceptions
{
    public class ImageDownloadException(string message) : Exception(message)
    {
    }

    public class UnsupportedImageTypeException : Exception
    {
        public UnsupportedImageTypeException() : base("Unsupported content type") { }
    }

    public class ImageTooLargeException : Exception
    {
        public ImageTooLargeException() : base("File size exceeds limit") { }
    }

    public class InvalidImageException : Exception
    {
        public InvalidImageException() : base("Invalid image file") { }
    }
}
