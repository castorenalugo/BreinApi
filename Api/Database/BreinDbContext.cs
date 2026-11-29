using Microsoft.EntityFrameworkCore;

public class BreinDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Resource> Resources => Set<Resource>();
}