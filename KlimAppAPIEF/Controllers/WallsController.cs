using KlimAppAPIEF.Data;
using KlimAppAPIEF.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KlimAppAPIEF.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WallsController(AppDbContext db) : ControllerBase
{
    private static IQueryable<WallDto> ToDto(IQueryable<Wall> q) =>
        q.Select(w => new WallDto(w.Id, w.Name, w.Height, w.Routes.Count));

    [HttpGet]
    public async Task<ActionResult<List<WallDto>>> GetAll() =>
        await ToDto(db.Walls.OrderBy(w => w.Name)).ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<WallDto>> GetById(int id)
    {
        var wall = await ToDto(db.Walls.Where(w => w.Id == id)).FirstOrDefaultAsync();
        return wall is null ? NotFound() : wall;
    }

    [HttpPost]
    public async Task<ActionResult<WallDto>> Create(WallInput input)
    {
        var wall = new Wall { Name = input.Name, Height = input.Height };
        db.Walls.Add(wall);
        await db.SaveChangesAsync();

        var dto = new WallDto(wall.Id, wall.Name, wall.Height, 0);
        return CreatedAtAction(nameof(GetById), new { id = wall.Id }, dto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, WallInput input)
    {
        var wall = await db.Walls.FindAsync(id);
        if (wall is null) return NotFound();

        wall.Name = input.Name;
        wall.Height = input.Height;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var wall = await db.Walls.FindAsync(id);
        if (wall is null) return NotFound();

        db.Walls.Remove(wall);   // de routes van deze wand gaan ook weg
        await db.SaveChangesAsync();
        return NoContent();
    }
}