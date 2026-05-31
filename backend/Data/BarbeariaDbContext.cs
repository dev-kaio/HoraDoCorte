using Microsoft.EntityFrameworkCore;

public class BarbeariaDbContext : DbContext
{
    public BarbeariaDbContext(DbContextOptions<BarbeariaDbContext> options) : base(options)
    {
    }
    public DbSet<Barbeiro> Barbeiros { get; set; } = null!;
    public DbSet<Cliente> Clientes { get; set; } = null!;
    public DbSet<Agendamento> Agendamentos { get; set; } = null!;

}