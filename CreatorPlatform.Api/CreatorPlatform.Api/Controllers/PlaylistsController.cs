using CreatorPlatform.Api.Data;
using CreatorPlatform.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CreatorPlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlaylistsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Playlist>>> GetAll()
        => await db.Playlists.AsNoTracking().ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Playlist>> GetById(int id)
    {
        var p = await db.Playlists
                        .Include(x => x.Items)
                        .ThenInclude(i => i.Content)
                        .FirstOrDefaultAsync(x => x.Id == id);
        return p is null ? NotFound() : p;
    }

    [HttpPost]
    public async Task<ActionResult<Playlist>> Create(Playlist p)
    {
        db.Playlists.Add(p);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = p.Id }, p);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Playlist p)
    {
        if (id != p.Id) return BadRequest();
        db.Entry(p).State = EntityState.Modified;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await db.Playlists.FindAsync(id);
        if (p is null) return NotFound();
        db.Playlists.Remove(p);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // ---- Itens da Playlist ----
    public record AddItemRequest(int ContentId, int OrderIndex);

    [HttpPost("{playlistId:int}/items")]
    public async Task<IActionResult> AddItem(int playlistId, AddItemRequest body)
    {
        var item = new PlaylistItem { PlaylistId = playlistId, ContentId = body.ContentId, OrderIndex = body.OrderIndex };
        db.PlaylistItems.Add(item);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{playlistId:int}/items/{contentId:int}")]
    public async Task<IActionResult> RemoveItem(int playlistId, int contentId)
    {
        var item = await db.PlaylistItems.FindAsync(playlistId, contentId);
        if (item is null) return NotFound();
        db.PlaylistItems.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }
}