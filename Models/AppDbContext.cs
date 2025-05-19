namespace beveikE_backend.Models;

using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Knyga { get; set; }
    public DbSet<Zanras> Žanras { get; set; }
    public DbSet<User> Naudotojas { get; set; }
    public DbSet<Client> Klientas { get; set; }
    public DbSet<Worker> Darbuotojas { get; set; }
    public DbSet<Admin> Administratorius { get; set; }
    public DbSet<Bookcase> Lentyna { get; set; }
    public DbSet<Order> Užsakymas { get; set; }
    public DbSet<Fine> Bauda { get; set; }
    public DbSet<KnygosKomentaras> Komentaras { get; set; }
    public DbSet<Megsta> Mėgsta { get; set; }

    public DbSet<Turi> Turi { get; set; }

    public DbSet<Apklausa> Apklausa { get; set; }
    public DbSet<Klausimas> Klausimas { get; set; }
    public DbSet<Atsakymas> Atsakymas { get; set; }
    public DbSet<Atsakymo_variantas> Atsakymo_variantas { get; set; }



    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Megsta>()
        .HasKey(m => new { m.fk_Knygaid_Knyga, m.fk_Klientasid_Naudotojas });

        base.OnModelCreating(modelBuilder);
         modelBuilder.Entity<Turi>()
        .HasKey(m => new { m.fk_Knygaid_Knyga, m.fk_Žanrasid_Žanras});
        base.OnModelCreating(modelBuilder);
    




    base.OnModelCreating(modelBuilder);
}


}