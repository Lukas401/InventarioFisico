using Microsoft.EntityFrameworkCore;
using NovoControle.Components.Models;

namespace NovoControle.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    { }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Maquina>()
            .HasIndex(x => x.Patrimonio)
            .IsUnique();

        modelBuilder.Entity<Maquina>()
            .HasIndex(x => x.Hostname)
            .IsUnique();

        modelBuilder.Entity<Maquina>()
            .HasIndex(x => x.ServiceTag)
            .IsUnique()
            .HasFilter("[ServiceTag] IS NOT NULL");

        base.OnModelCreating(modelBuilder);
    }
    public DbSet<Maquina> Maquinas { get; set; }
}