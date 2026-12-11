using BancoAulaFinal.API.Models.Entidades;
using Microsoft.EntityFrameworkCore;

namespace BancoAulaFinal.API.Data;

public class BancoContext : DbContext
{
    public BancoContext(DbContextOptions<BancoContext> options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Conta> Contas => Set<Conta>();
    public DbSet<Agencia> Agencias => Set<Agencia>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // Restrições de unicidade (RF01)
        mb.Entity<Cliente>()
            .HasIndex(c => c.Cpf)
            .IsUnique();

        mb.Entity<Conta>()
            .HasIndex(c => c.Numero)
            .IsUnique();

        // Precisão monetária decimal(12,2) (RF01 e RNF01)
        mb.Entity<Conta>()
            .Property(c => c.Saldo)
            .HasPrecision(12, 2);

        // Enum armazenado como texto no banco (RF01)
        mb.Entity<Conta>()
            .Property(c => c.Tipo)
            .HasConversion<string>();
    }
}
