namespace MovieRecommendationAPI.DTOs
{
    public class WatchListMovieDto
    {
        public int MovieId { get; set; }

        public string MovieTitle { get; set; } = string.Empty;

        public string PosterPath { get; set; } = string.Empty;
    }
}