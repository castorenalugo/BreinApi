
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
public class EnrollmentsController : ControllerBase
{
    [HttpPost("api/v1/enrollments")]
    public async Task<IActionResult> Enroll(
        [FromBody] EnrollSectionRequest request,
        [FromServices] BreinDbContext db,
        CancellationToken ct)
    {
        var section = await db.Sections
            .Include(s => s.Questions)
            .FirstOrDefaultAsync(s => s.Id == request.SectionId, ct);

        if (section is null)
            return NotFound("Section not found.");

        var existing = await db.SectionEnrollments
            .AnyAsync(e =>
                e.User == request.User &&
                e.Section.Id == request.SectionId, ct);

        if (existing)
            return Conflict("Already enrolled in this section.");

        var enrollment = new SectionEnrollment
        {
            User = request.User,
            Section = section
        };

        db.SectionEnrollments.Add(enrollment);

        foreach (var question in section.Questions)
        {
            db.Quizzes.Add(new Quiz
            {
                Question = question,
                Enrollment = enrollment,
                Level = 0,
                NextReviewAt = DateTimeOffset.UtcNow
            });
        }

        await db.SaveChangesAsync(ct);

        return Ok(new
        {
            enrollment.Id,
            enrollment.User,
            Section = new
            {
                section.Id,
                section.Name,
                section.Order,
                section.ResourceId
            },
            QuestionsEnrolled = section.Questions.Count
        });
    }
}

public record EnrollSectionRequest(string User, long SectionId);
