
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class QuestionsController : ControllerBase
{
    [HttpGet("api/v1/questions/due")]
    public async Task<IActionResult> GetDueQuestion([FromServices] BreinDbContext db, CancellationToken ct)
    {
        var dueQuestions = await db.Questions
            .AsNoTracking()
            .Where(q => q.NextReviewAt <= DateTimeOffset.UtcNow)
            .OrderBy(q => q.NextReviewAt)
            .ToListAsync(ct);

        return Ok(dueQuestions);
    }
}


public record CreateQuestionRequest(
    long ResourceId,
    string SectionName,
    string Question,
    string Answer);

public record GradeQuestionRequest(bool IsCorrect);