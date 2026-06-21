using MovieRecommendationAPI.Models;

namespace MovieRecommendationAPI.Repositories
{
    public interface IWatchListRepository
    {
        Task<List<WatchListMovie>> GetWatchListAsync();

        Task AddMovieAsync(WatchListMovie movie);
        Task DeleteByMovieIdAsync(int movieId);
        Task DeleteMovieAsync(int movieId);

        Task SaveChangesAsync();
    }
}