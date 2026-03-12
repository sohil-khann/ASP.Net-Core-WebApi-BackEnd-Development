using MovieInfo.DTOs;
using MovieInfo.Models;

namespace MovieInfo.Services;

public class MovieService : IMovieService
{
    private readonly List<Movie> _movies =
    [
        new() { Id = 1, Title = "Inception", Genre = "Sci-Fi", Year = 2010 },
        new() { Id = 2, Title = "The Dark Knight", Genre = "Action", Year = 2008 },
        new() { Id = 3, Title = "Interstellar", Genre = "Sci-Fi", Year = 2014 }
    ];

    private int _nextId = 4;

    public IEnumerable<MovieDto> GetAll() => _movies.Select(ToDto);

    public MovieDto? GetById(int id)
    {
        var movie = _movies.FirstOrDefault(x => x.Id == id);
        return movie is null ? null : ToDto(movie);
    }

    public MovieDto Add(MovieCreateDto request)
    {
        var movie = new Movie
        {
            Id = _nextId++,
            Title = request.Title.Trim(),
            Genre = request.Genre.Trim(),
            Year = request.Year
        };

        _movies.Add(movie);
        return ToDto(movie);
    }

    public bool Delete(int id)
    {
        var movie = _movies.FirstOrDefault(x => x.Id == id);
        if (movie is null)
        {
            return false;
        }

        return _movies.Remove(movie);
    }

    public IEnumerable<MovieDto> SearchLocal(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Array.Empty<MovieDto>();
        }

        return _movies
            .Where(x => x.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        x.Genre.Contains(query, StringComparison.OrdinalIgnoreCase))
            .Select(ToDto);
    }

    private static MovieDto ToDto(Movie movie) => new()
    {
        Id = movie.Id,
        Title = movie.Title,
        Genre = movie.Genre,
        Year = movie.Year
    };
}
