using Microsoft.EntityFrameworkCore;
using MovieRecommendationAPI.Data;
using MovieRecommendationAPI.Models;

namespace MovieRecommendationAPI.Repositories
{
    public class WatchListRepository : IWatchListRepository
    {
        private readonly ApplicationDbContext _context;

        public WatchListRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task DeleteByMovieIdAsync(int movieId)
        {
            var movie =
                await _context.WatchListMovies
                .FirstOrDefaultAsync(x => x.MovieId == movieId);

            if (movie != null)
            {
                _context.WatchListMovies.Remove(movie);

                await _context.SaveChangesAsync();
            }
        }
        public async Task<List<WatchListMovie>> GetWatchListAsync()
        {
            return await _context.WatchListMovies.ToListAsync();
        }

        public async Task AddMovieAsync(WatchListMovie movie)
        {
            await _context.WatchListMovies.AddAsync(movie);
        }

        public async Task DeleteMovieAsync(int movieId)
        {
            var movie = await _context.WatchListMovies
                .FirstOrDefaultAsync(x => x.MovieId == movieId);

            if (movie != null)
            {
                _context.WatchListMovies.Remove(movie);
            }
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}