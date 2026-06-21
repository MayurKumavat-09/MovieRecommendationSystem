using Microsoft.EntityFrameworkCore;
using MovieRecommendationAPI.Data;
using MovieRecommendationAPI.Models;

namespace MovieRecommendationAPI.Repositories
{
    public class FavoriteRepository : IFavoriteRepository
    {
        private readonly ApplicationDbContext _context;

        public FavoriteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<FavoriteMovie>> GetFavoritesAsync()
        {
            return await _context.FavoriteMovies.ToListAsync();
        }

        public async Task AddFavoriteAsync(FavoriteMovie movie)
        {
            await _context.FavoriteMovies.AddAsync(movie);
        }
        public async Task DeleteByMovieIdAsync(int movieId)
        {
            var movie =
                await _context.FavoriteMovies
                .FirstOrDefaultAsync(x => x.MovieId == movieId);

            if (movie != null)
            {
                _context.FavoriteMovies.Remove(movie);

                await _context.SaveChangesAsync();
            }
        }
        public async Task DeleteFavoriteAsync(int movieId)
        {
            var movie = await _context.FavoriteMovies
                .FirstOrDefaultAsync(x => x.MovieId == movieId);

            if (movie != null)
            {
                _context.FavoriteMovies.Remove(movie);
            }
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}