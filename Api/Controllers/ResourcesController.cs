
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
public class ResourcesController : ControllerBase
{
    // GET ALL
    [HttpGet("api/v1/resources")]
    public async Task<IActionResult> GetAll(
        [FromServices] BreinDbContext db,
        CancellationToken ct)
    {
        var resources = await db.Resources
            .AsNoTracking()
            .OrderBy(r => r.Name)
            .Select(r => new
            {
                r.Id,
                r.Name,
                r.CreatedAt,
                SectionsCount = r.Sections.Count
            })
            .ToListAsync(ct);

        return Ok(resources);
    }

    // POST
    [HttpPost("api/v1/resources")]
    public async Task<IActionResult> Create(
        [FromBody] CreateResourceRequest request,
        [FromServices] BreinDbContext db,
        CancellationToken ct)
    {
        var resource = new Resource
        {
            Name = request.Name
        };

        foreach (var sectionRequest in request.Sections ?? [])
        {
            resource.Sections.Add(new Section
            {
                Name = sectionRequest.Name,
                Order = sectionRequest.Order,
                Resource = resource
            });
        }

        db.Resources.Add(resource);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(
            nameof(GetAll),
            new { },
            new {
            resource.Id,
            resource.Name,
            resource.CreatedAt,
            Sections = resource.Sections.Select(s => new
            {
                s.Id,
                s.Name,
                s.Order
            })
        });
    }

    // PUT
    [HttpPut("api/v1/resources/{id:long}")]
    public async Task<IActionResult> Update(
        long id,
        [FromBody] UpdateResourceRequest request,
        [FromServices] BreinDbContext db,
        CancellationToken ct)
    {
        var resource = await db.Resources
            .FirstOrDefaultAsync(r => r.Id == id, ct);

        if (resource is null)
            return NotFound();

        resource.Name = request.Name;

        await db.SaveChangesAsync(ct);

        return Ok(resource);
    }
}

public record CreateSectionRequest(
    string Name,
    int Order);

public record CreateResourceRequest(
    string Name,
    List<CreateSectionRequest>? Sections = null);

public record UpdateResourceRequest(string Name);
