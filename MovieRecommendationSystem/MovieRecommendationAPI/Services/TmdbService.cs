using Newtonsoft.Json.Linq;

namespace MovieRecommendationAPI.Services
{
    public class TmdbService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public TmdbService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> SearchMovie(string movieName)
        {
            string apiKey = _configuration["TMDB:ApiKey"]!;

            string url =
                $"https://api.themoviedb.org/3/search/movie?api_key={apiKey}&query={movieName}";

            return await _httpClient.GetStringAsync(url);
        }

        public async Task<string> GetTrendingMovies()
        {
            string apiKey = _configuration["TMDB:ApiKey"]!;

            string url =
                $"https://api.themoviedb.org/3/trending/movie/day?api_key={apiKey}";

            return await _httpClient.GetStringAsync(url);
        }

        public async Task<string> GetMovieDetails(int id)
        {
            string apiKey = _configuration["TMDB:ApiKey"]!;

            string url =
                $"https://api.themoviedb.org/3/movie/{id}?api_key={apiKey}";

            return await _httpClient.GetStringAsync(url);
        }
    }
}