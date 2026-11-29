public class SectionEnrollment
{
    public long Id { get; set; }

    public required string User { get; set; }
    public required Section Section { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}