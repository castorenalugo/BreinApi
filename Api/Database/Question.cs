public class Question
{
    public long Id { get; set; }
    public required string Text { get; set; }
    public required string Answer { get; set; }
    public required Resource Resource { get; set; }

    public DateTimeOffset? LastResponse { get; set; }
    public DateTimeOffset NextReviewAt { get; set; }
    public int Level { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
