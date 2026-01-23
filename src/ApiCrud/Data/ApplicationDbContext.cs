using Microsoft.EntityFrameworkCore;

using ApiCrud.Models;

namespace ApiCrud.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Représente la table "Employes" en base de données
    public DbSet<Employe> Employes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuration de la table
        modelBuilder.Entity<Employe>()
            .HasKey(e => e.Id);

        modelBuilder.Entity<Employe>()
            .HasIndex(e => e.Email)
            .IsUnique();
    }
}
