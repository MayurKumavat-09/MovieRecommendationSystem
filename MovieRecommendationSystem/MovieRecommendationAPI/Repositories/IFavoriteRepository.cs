using MovieRecommendationAPI.Models;

namespace MovieRecommendationAPI.Repositories
{
    public interface IFavoriteRepository
    {
        Task<List<FavoriteMovie>> GetFavoritesAsync();

        Task AddFavoriteAsync(FavoriteMovie movie);
        Task DeleteByMovieIdAsync(int movieId);
        Task DeleteFavoriteAsync(int movieId);

        Task SaveChangesAsync();
    }
}