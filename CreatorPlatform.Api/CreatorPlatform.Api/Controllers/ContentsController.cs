using CreatorPlatform.Api.Data;
using CreatorPlatform.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CreatorPlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ContentsController(AppDbContext db) => _db = db;

    // GET: api/contents
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Content>>> GetAll()
        => Ok(await _db.Contents.AsNoTracking().ToListAsync());

    // GET: api/contents/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Content>> GetById(int id)
    {
        var entity = await _db.Contents.FindAsync(id);
        return entity is null ? NotFound() : Ok(entity);
    }

    // POST: api/contents
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Content>> Create([FromBody] Content input)
    {
        if (string.IsNullOrWhiteSpace(input.Title))
            return BadRequest("Title é obrigatório.");

        // PublishedAt pode vir vazio; se vier default, seta agora em UTC
        if (input.PublishedAt == default)
            input.PublishedAt = DateTime.UtcNow;

        _db.Contents.Add(input);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = input.Id }, input);
    }

    // PUT: api/contents/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] Content input)
    {
        if (id != input.Id) return BadRequest("Id da rota difere do corpo.");

        var exists = await _db.Contents.AnyAsync(c => c.Id == id);
        if (!exists) return NotFound();

        _db.Entry(input).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/contents/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _db.Contents.FindAsync(id);
        if (entity is null) return NotFound();

        _db.Contents.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
