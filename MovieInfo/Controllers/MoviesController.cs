using Microsoft.AspNetCore.Mvc;
using MovieInfo.DTOs;
using MovieInfo.Services;

namespace MovieInfo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController(IMovieService movieService, IExternalMovieService externalMovieService) : ControllerBase
{
    private readonly IMovieService _movieService = movieService;
    private readonly IExternalMovieService _externalMovieService = externalMovieService;

    [HttpGet]
    public ActionResult<IEnumerable<MovieDto>> GetAll()
    {
        return Ok(_movieService.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<MovieDto> GetById(int id)
    {
        var movie = _movieService.GetById(id);
        return movie is null ? NotFound() : Ok(movie);
    }

    [HttpGet("search")]
    public async Task<ActionResult<MovieSearchResponseDto>> Search([FromQuery] string query, CancellationToken cancellationToken)
    {
        var localResults = _movieService.SearchLocal(query).ToArray();
        var externalResults = (await _externalMovieService.SearchMoviesAsync(query, cancellationToken)).ToArray();

        var response = new MovieSearchResponseDto
        {
            Query = query,
            LocalResults = localResults,
            ExternalResults = externalResults
        };

        return Ok(response);
    }

    [HttpPost]
    public ActionResult<MovieDto> Create([FromBody] MovieCreateDto request)
    {
        var created = _movieService.Add(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        return _movieService.Delete(id) ? NoContent() : NotFound();
    }
}
