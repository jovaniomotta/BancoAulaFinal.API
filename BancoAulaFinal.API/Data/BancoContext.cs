using BancoAulaFinal.API.Models.Entidades;
using Microsoft.EntityFrameworkCore;

namespace BancoAulaFinal.API.Data;

public class BancoContext : DbContext
{
    public BancoContext(DbContextOptions<BancoContext> options) : base(options) { }
    
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Conta> Contas => Set<Conta>();
    public DbSet<Agencia> Agencias => Set<Agencia>();
    public DbSet<Transacao> Transacoes => Set<Transacao>();
    public DbSet<Emprestimo> Emprestimos => Set<Emprestimo>();
    public DbSet<Parcela> Parcelas => Set<Parcela>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
    
        mb.Entity<Cliente>()
            .HasIndex(c => c.Cpf)
            .IsUnique();

        mb.Entity<Conta>()
            .HasIndex(c => c.Numero)
            .IsUnique();

        mb.Entity<Conta>()
            .Property(c => c.Saldo)
            .HasPrecision(12, 2);

        mb.Entity<Conta>()
            .Property(c => c.Tipo)
            .HasConversion<string>();

         mb.Entity<Transacao>().Property(t => t.Valor).HasPrecision(12, 2);

        mb.Entity<Transacao>().Property(t => t.Tipo).HasConversion<string>(); 

        mb.Entity<Emprestimo>().Property(e => e.ValorSolicitado).HasPrecision(12, 2);
        mb.Entity<Emprestimo>().Property(e => e.TaxaJurosMensal).HasPrecision(5, 4);
        mb.Entity<Emprestimo>().Property(e => e.Status).HasConversion<string>();

        mb.Entity<Parcela>().Property(p => p.Valor).HasPrecision(12, 2);
        mb.Entity<Parcela>().Property(p => p.Status).HasConversion<string>();

        mb.Entity<Emprestimo>()
        .HasOne(e => e.Conta)
        .WithMany(c => c.Emprestimos)
        .HasForeignKey(e => e.ContaId)
        .OnDelete(DeleteBehavior.Restrict);
  
    }
}
