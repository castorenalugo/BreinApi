public class Section
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public int Order { get; set; }

    public long ResourceId { get; set; }
    public required Resource Resource { get; set; }

    public ICollection<Question> Questions { get; set; } = [];
}