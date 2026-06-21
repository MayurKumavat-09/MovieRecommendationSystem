using Microsoft.AspNetCore.Mvc;
using MovieRecommendationAPI.Services;

namespace MovieRecommendationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly TmdbService _tmdbService;

        public MoviesController(TmdbService tmdbService)
        {
            _tmdbService = tmdbService;
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchMovie(string name)
        {
            var movies =
                await _tmdbService.SearchMovie(name);

            return Ok(movies);
        }

        [HttpGet("trending")]
        public async Task<IActionResult> TrendingMovies()
        {
            var movies =
                await _tmdbService.GetTrendingMovies();

            return Ok(movies);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovieDetails(int id)
        {
            var movie =
                await _tmdbService.GetMovieDetails(id);

            return Ok(movie);
        }
    }
}