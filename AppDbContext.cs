using System;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Visitor Entity (For Raw SQL)
    public DbSet<Visitor> Visitors { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Visitor>().HasNoKey(); // No Primary Key for SP Result
        base.OnModelCreating(modelBuilder);
    }
}

