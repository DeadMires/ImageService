using ImageService.Models;
using Microsoft.EntityFrameworkCore;


namespace ImageService.Data
{   
    public class ImageDbContext : DbContext
    {
        public DbSet<ImageEntity> Images => Set<ImageEntity>();

        public ImageDbContext(DbContextOptions<ImageDbContext> options)
            : base(options)
        {
        }
    }
}
