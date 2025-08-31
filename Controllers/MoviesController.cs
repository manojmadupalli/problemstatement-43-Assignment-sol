using Microsoft.AspNetCore.Mvc;

using MovieCatalogApi.Models.Dtos;



[ApiController]
[Route("api/movies")]
public class MoviesController : ControllerBase
{
    private readonly IMovieService _movieService;
    private readonly IDirectorService _directorService;

    public MoviesController(IMovieService movieService, IDirectorService directorService)
    {
        _movieService = movieService;
        _directorService = directorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var movies = await _movieService.GetAllAsync();
        return Ok(movies);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var movie = await _movieService.GetByIdAsync(id);
        if (movie == null)
            return NotFound();
        return Ok(movie);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MovieDto movieDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var directorExists = await _directorService.GetByIdAsync(movieDto.DirectorId) != null;
        if (!directorExists)
            return BadRequest($"Director with ID {movieDto.DirectorId} does not exist.");

        var movie = new Movie
        {
            Title = movieDto.Title,
            ReleaseYear = movieDto.ReleaseYear,
            DirectorId = movieDto.DirectorId
        };

        var created = await _movieService.CreateAsync(movie);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] MovieDto movieDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var directorExists = await _directorService.GetByIdAsync(movieDto.DirectorId) != null;
        if (!directorExists)
            return BadRequest($"Director with ID {movieDto.DirectorId} does not exist.");

        var movie = new Movie
        {
            Id = id,
            Title = movieDto.Title,
            ReleaseYear = movieDto.ReleaseYear,
            DirectorId = movieDto.DirectorId
        };

        var updated = await _movieService.UpdateAsync(id, movie);
        if (updated == null)
            return NotFound();

        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _movieService.DeleteAsync(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
