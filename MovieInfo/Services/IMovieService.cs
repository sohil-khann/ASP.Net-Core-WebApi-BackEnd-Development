using MovieInfo.DTOs;
using MovieInfo.Models;

namespace MovieInfo.Services;

public interface IMovieService
{
    IEnumerable<MovieDto> GetAll();
    MovieDto? GetById(int id);
    MovieDto Add(MovieCreateDto request);
    bool Delete(int id);
    IEnumerable<MovieDto> SearchLocal(string query);
}
