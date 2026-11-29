public class Quiz
{
    public long Id { get; set; }

    public required SectionEnrollment Enrollment { get; set; }
    public long QuestionId { get; set; }
    public required Question Question { get; set; }

    public DateTimeOffset? LastResponse { get; set; }
    public DateTimeOffset NextReviewAt { get; set; }
    public int Level { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}