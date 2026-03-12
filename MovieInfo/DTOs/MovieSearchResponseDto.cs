using MovieInfo.Models;

namespace MovieInfo.DTOs;

public class MovieSearchResponseDto
{
    public string Query { get; set; } = string.Empty;
    public IEnumerable<MovieDto> LocalResults { get; set; } = Array.Empty<MovieDto>();
    public IEnumerable<ExternalMovieDto> ExternalResults { get; set; } = Array.Empty<ExternalMovieDto>();
}
