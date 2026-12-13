
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
public class QuestionsController : ControllerBase
{
    [HttpGet("api/v1/questions")]
    public async Task<IActionResult> GetAll(
        [FromServices] BreinDbContext db,
        CancellationToken ct)
    {
        var questions = await db.Questions
            .AsNoTracking()
            .ToListAsync(ct);

        return Ok(questions.Select(question =>
            new 
            {
                Id = question.Id,
                Text = question.Text,
                Answer = question.Answer
            }));
    }
    
    [HttpGet("api/v1/sections/{sectionId:long}/questions")]
    public async Task<IActionResult> GetAll(
        long sectionId,
        [FromServices] BreinDbContext db,
        CancellationToken ct)
    {
        var questions = await db.Questions
            .AsNoTracking()
            .Where(q => q.Section.Id == sectionId)
            .ToListAsync(ct);

        return Ok(questions.Select(question =>
            new 
            {
                Id = question.Id,
                Text = question.Text,
                Answer = question.Answer
            }));
    }

    [HttpPost("api/v1/questions")]
    public async Task<IActionResult> Create(
        [FromBody] CreateQuestionRequest request,
        [FromServices] BreinDbContext db,
        CancellationToken ct)
    {
        var section = await db.Sections
            .FirstOrDefaultAsync(s => s.Id == request.SectionId, ct);

        if (section is null)
            return NotFound("Section not found.");

        var question = new Question
        {
            Text = request.Text,
            Answer = request.Answer,
            Section = section,
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.Questions.Add(question);

        // Find all existing enrollments for this section
        var enrollments = await db.SectionEnrollments
            .Where(e => e.Section.Id == request.SectionId)
            .ToListAsync(ct);

        // Create a quiz for every enrolled user
        foreach (var enrollment in enrollments)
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

        return CreatedAtAction(
            nameof(GetAll),
            new { },
            new
            {
                question.Id,
                question.Text,
                question.Answer,
                question.SectionId,
                EnrollmentsUpdated = enrollments.Count
            });
    }

    [HttpPut("api/v1/questions/{id:long}")]
    public async Task<IActionResult> Update(
        long id,
        [FromBody] UpdateQuestionRequest request,
        [FromServices] BreinDbContext db,
        CancellationToken ct)
    {
        var question = await db.Questions.FirstOrDefaultAsync(q => q.Id == id, ct);

        if (question is null)
            return NotFound();

        if (request.Text is not null)
            question.Text = request.Text;

        if (request.Answer is not null)
            question.Answer = request.Answer;

        await db.SaveChangesAsync(ct);

        return Ok(
            new
            {
                Id = question.Id,
                Text = question.Text,
                Answer = question.Answer
            });
    }
}

public record CreateQuestionRequest(
    long SectionId,
    string Text,
    string Answer);

public record UpdateQuestionRequest(
    string? Text,
    string? Answer);
