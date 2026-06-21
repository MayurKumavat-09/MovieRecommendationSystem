using Microsoft.AspNetCore.Mvc;
using MovieRecommendationAPI.DTOs;
using MovieRecommendationAPI.Models;
using MovieRecommendationAPI.Repositories;

namespace MovieRecommendationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FavoritesController : ControllerBase
    {
        private readonly IFavoriteRepository _repository;

        public FavoritesController(IFavoriteRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetFavorites()
        {
            return Ok(await _repository.GetFavoritesAsync());
        }

        [HttpPost]
        public async Task<IActionResult> AddFavorite(FavoriteMovieDto dto)
        {
            var favorites = await _repository.GetFavoritesAsync();

            var existingMovie =
                favorites.FirstOrDefault(x => x.MovieId == dto.MovieId);

            if (existingMovie != null)
            {
                await _repository.DeleteFavoriteAsync(dto.MovieId);
                await _repository.SaveChangesAsync();

                return Ok("Removed from Favorites");
            }

            var movie = new FavoriteMovie
            {
                MovieId = dto.MovieId,
                MovieTitle = dto.MovieTitle,
                PosterPath = dto.PosterPath
            };

            await _repository.AddFavoriteAsync(movie);
            await _repository.SaveChangesAsync();

            return Ok("Added to Favorites");
        }

        [HttpDelete("{movieId}")]
        public async Task<IActionResult> DeleteFavorite(int movieId)
        {
            await _repository.DeleteFavoriteAsync(movieId);
            await _repository.SaveChangesAsync();

            return Ok("Removed from Favorites");
        }
    }
}