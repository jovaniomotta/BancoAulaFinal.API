using BancoAulaFinal.API.Data;
using BancoAulaFinal.API.Models.Entidades;
using BancoAulaFinal.API.Models.Enums;
using BancoAulaFinal.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BancoAulaFinal.API.Repositories;

public class ContaRepository : IContaRepository
{
    private readonly BancoContext _context;

    public ContaRepository(BancoContext context) => _context = context;

    public async Task<IEnumerable<Conta>> ListarComFiltrosAsync(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa)
    {
        var consulta = _context.Contas.AsNoTracking().AsQueryable();

        if (clienteId.HasValue) consulta = consulta.Where(c => c.ClienteId == clienteId.Value);
        if (agenciaId.HasValue) consulta = consulta.Where(c => c.AgenciaId == agenciaId.Value);
        if (tipo.HasValue) consulta = consulta.Where(c => c.Tipo == tipo.Value);
        if (ativa.HasValue) consulta = consulta.Where(c => c.Ativa == ativa.Value);

        return await consulta.ToListAsync();
    }

    public async Task<Conta?> BuscarPorIdComDetalhesAsync(int id) =>
        await _context.Contas
            .AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Agencia)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<Conta?> BuscarPorIdParaEncerramentoAsync(int id) =>
        await _context.Contas
            /*.Include(c => c.Emprestimos)*/
            /*.Include(c => c.Cartoes)*/
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<bool> VerificarNumeroExisteAsync(string numero) =>
        await _context.Contas.AnyAsync(c => c.Numero == numero);

    public async Task CadastrarAsync(Conta conta)
    {
        _context.Contas.Add(conta);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Conta conta)
    {
        _context.Contas.Update(conta);
        await _context.SaveChangesAsync();
    }
    public async Task<Conta?> BuscarPorIdParaMovimentacaoAsync(int id) =>
    await _context.Contas.FirstOrDefaultAsync(c => c.Id == id);

}
