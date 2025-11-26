using Microsoft.EntityFrameworkCore;

namespace TestProject.Database;

public class PostgresDbContext(DbContextOptions<PostgresDbContext> options) : DbContext(options)
{
    public DbSet<TestEntity> TestEntities { get; set; }
}