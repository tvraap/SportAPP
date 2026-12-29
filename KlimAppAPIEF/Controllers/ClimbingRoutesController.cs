using KlimAppAPIEF.Data;
using KlimAppAPIEF.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KlimAppAPIEF.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoutesController(AppDbContext db) : ControllerBase
{
    private static IQueryable<RouteDto> ToDto(IQueryable<ClimbingRoute> q) =>
        q.Select(r => new RouteDto(r.Id, r.Name, r.Grade, r.Color, r.WallId, r.Wall!.Name));

    [HttpGet]
    public async Task<ActionResult<List<RouteDto>>> GetAll(int? wallId)
    {
        IQueryable<ClimbingRoute> query = db.Routes;
        if (wallId is not null) query = query.Where(r => r.WallId == wallId);
        return await ToDto(query.OrderBy(r => r.Grade)).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RouteDto>> GetById(int id)
    {
        var route = await ToDto(db.Routes.Where(r => r.Id == id)).FirstOrDefaultAsync();
        return route is null ? NotFound() : route;
    }

    [HttpPost]
    public async Task<ActionResult<RouteDto>> Create(RouteInput input)
    {
        if (!await db.Walls.AnyAsync(w => w.Id == input.WallId))
            return BadRequest("Onbekende wand.");

        var route = new ClimbingRoute
        {
            Name = input.Name,
            Grade = input.Grade,
            Color = input.Color,
            WallId = input.WallId
        };
        db.Routes.Add(route);
        await db.SaveChangesAsync();

        var dto = await ToDto(db.Routes.Where(r => r.Id == route.Id)).FirstAsync();
        return CreatedAtAction(nameof(GetById), new { id = route.Id }, dto);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, RouteInput input)
    {
        var route = await db.Routes.FindAsync(id);
        if (route is null) return NotFound();
        if (!await db.Walls.AnyAsync(w => w.Id == input.WallId))
            return BadRequest("Onbekende wand.");

        route.Name = input.Name;
        route.Grade = input.Grade;
        route.Color = input.Color;
        route.WallId = input.WallId;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var route = await db.Routes.FindAsync(id);
        if (route is null) return NotFound();

        db.Routes.Remove(route);
        await db.SaveChangesAsync();
        return NoContent();
    }
}