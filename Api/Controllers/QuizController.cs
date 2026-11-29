
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
public class QuizzesController : ControllerBase
{
    private static readonly int[] Intervals = [1, 3, 7, 15, 45];

    [HttpGet("api/v1/quizzes/due")]
    public async Task<IActionResult> GetDue(
        [FromQuery] string user,
        [FromServices] BreinDbContext db,
        CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;

        var dueQuestions = await db.Quizzes
            .AsNoTracking()
            .Where(q =>
                q.Enrollment.User == user &&
                q.NextReviewAt <= now)
            .OrderBy(q => q.NextReviewAt)
            .Select(q => new
            {
                q.Id,
                q.Enrollment.User,
                SectionId = q.Question.Section.Id,
                SectionName = q.Question.Section.Name,
                ResourceId = q.Question.Section.Resource.Id,
                ResourceName = q.Question.Section.Resource.Name,
                QuestionId = q.Question.Id,
                q.Question.Text,
                q.Question.Answer,
                q.Level,
                q.NextReviewAt
            })
            .ToListAsync(ct);

        return Ok(dueQuestions);
    }

    [HttpPost("api/v1/quizzes/{id:long}/grade")]
    public async Task<IActionResult> Grade(
        long id,
        [FromBody] GradeQuizRequest request,
        [FromServices] BreinDbContext db,
        CancellationToken ct)
    {
        var quiz = await db.Quizzes.FirstOrDefaultAsync(q => q.Id == id, ct);

        if (quiz is null)
            return NotFound();

        var maxIndex = Intervals.Length - 1;
        var currentLevel = Math.Clamp(quiz.Level, 0, maxIndex);

        var nextLevel = request.IsCorrect
            ? Math.Min(currentLevel + 1, maxIndex)
            : Math.Max(currentLevel - 1, 0);

        var now = DateTimeOffset.UtcNow;
        var daysToAdd = Intervals[nextLevel];

        quiz.Level = nextLevel;
        quiz.LastResponse = now;
        quiz.NextReviewAt = now.AddDays(daysToAdd);

        await db.SaveChangesAsync(ct);

        return Ok(new
        {
            quiz.Id,
            quiz.QuestionId,
            quiz.Level,
            IntervalDays = daysToAdd,
            quiz.LastResponse,
            quiz.NextReviewAt
        });
    }
}

public record CreateQuizRequest(string User, long QuestionId);

public record GradeQuizRequest(bool IsCorrect);
