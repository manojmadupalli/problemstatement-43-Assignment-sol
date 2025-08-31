using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

using MovieCatalogApi.Models.Dtos;


[ApiController]
[Route("api/directors")]
public class DirectorsController : ControllerBase
{
    private readonly IDirectorService _directorService;

    public DirectorsController(IDirectorService directorService)
    {
        _directorService = directorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var directors = await _directorService.GetAllAsync();
        return Ok(directors);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var director = await _directorService.GetByIdAsync(id);
        if (director == null)
            return NotFound();
        return Ok(director);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DirectorDto directorDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var director = new Director
        {
            Name = directorDto.Name
        };

        var created = await _directorService.CreateAsync(director);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] DirectorDto directorDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var director = new Director
        {
            Id = id,
            Name = directorDto.Name
        };

        var updated = await _directorService.UpdateAsync(id, director);
        if (updated == null)
            return NotFound();

        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _directorService.DeleteAsync(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
