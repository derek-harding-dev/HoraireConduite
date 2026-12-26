using HoraireConduite.Models;
using Microsoft.EntityFrameworkCore;

namespace HoraireConduite.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Eleve> Eleves => Set<Eleve>();
    public DbSet<Moniteur> Moniteurs => Set<Moniteur>();
    public DbSet<RendezVous> RendezVous => Set<RendezVous>();
}
