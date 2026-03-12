using MovieInfo.Models;

namespace MovieInfo.Services;

public interface IExternalMovieService
{
    Task<IEnumerable<ExternalMovieDto>> SearchMoviesAsync(string query, CancellationToken cancellationToken = default);
    Task<ExternalMovieDto?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
}
