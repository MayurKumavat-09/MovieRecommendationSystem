using Microsoft.AspNetCore.Mvc;
using MovieRecommendationAPI.DTOs;
using MovieRecommendationAPI.Models;
using MovieRecommendationAPI.Repositories;

namespace MovieRecommendationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WatchListController : ControllerBase
    {
        private readonly IWatchListRepository _repository;

        public WatchListController(IWatchListRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetWatchList()
        {
            return Ok(await _repository.GetWatchListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> AddMovie(WatchListMovieDto dto)
        {
            var watchList = await _repository.GetWatchListAsync();

            var existingMovie =
                watchList.FirstOrDefault(x => x.MovieId == dto.MovieId);

            if (existingMovie != null)
            {
                await _repository.DeleteMovieAsync(dto.MovieId);
                await _repository.SaveChangesAsync();

                return Ok("Removed from WatchList");
            }

            var movie = new WatchListMovie
            {
                MovieId = dto.MovieId,
                MovieTitle = dto.MovieTitle,
                PosterPath = dto.PosterPath
            };

            await _repository.AddMovieAsync(movie);
            await _repository.SaveChangesAsync();

            return Ok("Added to WatchList");
        }

        [HttpDelete("{movieId}")]
        public async Task<IActionResult> DeleteMovie(int movieId)
        {
            await _repository.DeleteMovieAsync(movieId);
            await _repository.SaveChangesAsync();

            return Ok("Removed from WatchList");
        }
    }
}