using Microsoft.EntityFrameworkCore;

public class BreinDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Resource> Resources => Set<Resource>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<Section> Sections => Set<Section>();
    public DbSet<SectionEnrollment> SectionEnrollments => Set<SectionEnrollment>();
}