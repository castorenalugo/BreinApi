
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
public class SectionsController : ControllerBase
{
    [HttpGet("api/v1/resources/{resourceId:long}/sections")]
    public async Task<IActionResult> GetAll(
        long resourceId,
        [FromServices] BreinDbContext db,
        [FromQuery] string user,
        CancellationToken ct)
    {
        var resourceExists = await db.Resources
            .AnyAsync(r => r.Id == resourceId, ct);

        if (!resourceExists)
            return NotFound("Resource not found.");

        var sections = await db.Sections
            .AsNoTracking()
            .Where(s => s.Resource.Id == resourceId)
            .OrderBy(s => s.Order)
            .Select(s => new
            {
                s.Id,
                s.Name,
                s.Order,
                s.ResourceId,
                QuestionsCount = s.Questions.Count,
                IsEnrolled = db.SectionEnrollments.Any(e =>
                    e.Section.Id == s.Id &&
                    e.User == user)
            })
            .ToListAsync(ct);

        return Ok(sections);
    }

    [HttpGet("api/v1/sections/{id:long}")]
    public async Task<IActionResult> Get(
        long id,
        [FromServices] BreinDbContext db,
        CancellationToken ct)
    {
        var section = await db.Sections
            .AsNoTracking()
            .Include(s => s.Resource)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (section is null)
            return NotFound("Section not found.");

        return Ok(new
        {
            section.Id,
            section.Name,
            section.Order,
            section.ResourceId,
            ResourceName = section.Resource.Name
        });
    }

    [HttpPost("api/v1/resources/{resourceId:long}/sections")]
    public async Task<IActionResult> Create(
        long resourceId,
        [FromBody] CreateSectionRequest request,
        [FromServices] BreinDbContext db,
        CancellationToken ct)
    {
        var resource = await db.Resources
            .FirstOrDefaultAsync(r => r.Id == resourceId, ct);

        if (resource is null)
            return NotFound("Resource not found.");

        var section = new Section
        {
            Name = request.Name,
            Order = request.Order,
            Resource = resource,
            ResourceId = resourceId
        };

        db.Sections.Add(section);
        await db.SaveChangesAsync(ct);

        return StatusCode(StatusCodes.Status201Created, new
        {
            section.Id,
            section.Name,
            section.Order,
            section.ResourceId
        });
    }

    // PUT
    [HttpPut("api/v1/sections/{id:long}")]
    public async Task<IActionResult> Update(
        long id,
        [FromBody] UpdateSectionRequest request,
        [FromServices] BreinDbContext db,
        CancellationToken ct)
    {
        var section = await db.Sections
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (section is null)
            return NotFound();

        section.Name = request.Name;
        section.Order = request.Order;

        await db.SaveChangesAsync(ct);

        return Ok(new
        {
            section.Id,
            section.Name,
            section.Order,
            section.ResourceId
        });
    }
}

public record UpdateSectionRequest(string Name, int Order);
