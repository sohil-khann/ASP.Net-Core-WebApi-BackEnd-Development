using Microsoft.AspNetCore.Mvc;
using MovieInfo.Services;

namespace MovieInfo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExternalController(IExternalMovieService externalMovieService) : ControllerBase
{
    private readonly IExternalMovieService _externalMovieService = externalMovieService;

    [HttpGet("{name}")]
    public async Task<IActionResult> GetByName(string name, CancellationToken cancellationToken)
    {
        var result = await _externalMovieService.GetByNameAsync(name, cancellationToken);
        return result is null ? NotFound(new { message = "Movie not found in external API." }) : Ok(result);
    }
}
