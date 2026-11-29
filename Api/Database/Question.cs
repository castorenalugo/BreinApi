public class Question
{
    public long Id { get; set; }
    public required string Text { get; set; }
    public required string Answer { get; set; }

    public long SectionId { get; set; }
    public required Section Section { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}