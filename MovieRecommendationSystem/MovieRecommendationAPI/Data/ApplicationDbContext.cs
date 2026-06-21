using Microsoft.EntityFrameworkCore;
using MovieRecommendationAPI.Models;

namespace MovieRecommendationAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<FavoriteMovie> FavoriteMovies { get; set; }

        public DbSet<WatchListMovie> WatchListMovies { get; set; }
    }
}