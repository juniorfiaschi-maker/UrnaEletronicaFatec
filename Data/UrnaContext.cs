using Microsoft.EntityFrameworkCore;

public class UrnaContext : DbContext
{
    public UrnaContext(DbContextOptions<UrnaContext> options) : base(options) { }

    public DbSet<Candidato> Candidatos { get; set; }
    public DbSet<Eleitor> Eleitores { get; set; }
    public DbSet<Mesario> Mesarios { get; set; }
    public DbSet<VotoEspecial> VotosEspeciais { get; set; }
}