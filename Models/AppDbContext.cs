namespace beveikE_backend.Models;

using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Knyga { get; set; }
    public DbSet<Zanras> Žanras { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) 
    {
       base.OnModelCreating(modelBuilder);
    }
}