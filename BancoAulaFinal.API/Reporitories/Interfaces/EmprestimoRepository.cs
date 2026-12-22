using BancoAulaFinal.API.Data;
using BancoAulaFinal.API.Models.Entidades;
using BancoAulaFinal.API.Models.Enums;
using BancoAulaFinal.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BancoAulaFinal.API.Repositories;

public class EmprestimoRepository : IEmprestimoRepository
{
    private readonly BancoContext _context;

    public EmprestimoRepository(BancoContext context) => _context = context;

    public async Task<decimal> SomarSaldoContasAtivasClienteAsync(int clienteId) =>
        await _context.Contas
            .Where(c => c.ClienteId == clienteId && c.Ativa)
            .SumAsync(c => c.Saldo);

    public void AdicionarSemSalvar(Emprestimo emprestimo) =>
        _context.Emprestimos.Add(emprestimo);

    public async Task<IEnumerable<Emprestimo>> ListarComFiltrosAsync(int? clienteId, StatusEmprestimo? status)
    {
        var query = _context.Emprestimos.AsNoTracking().AsQueryable();

        if (clienteId.HasValue)
            query = query.Where(e => e.ClienteId == clienteId.Value);

        if (status.HasValue)
            query = query.Where(e => e.Status == status.Value);

        return await query.OrderByDescending(e => e.DataSolicitacao).ToListAsync();
    }

    public async Task<Emprestimo?> BuscarPorIdComParcelasAsync(int id) =>
        await _context.Emprestimos
            .Include(e => e.Conta)
            .Include(e => e.Parcelas.OrderBy(p => p.Numero))
            .FirstOrDefaultAsync(e => e.Id == id);

    public async Task SalvarAlteracoesAsync() =>
        await _context.SaveChangesAsync();
}
