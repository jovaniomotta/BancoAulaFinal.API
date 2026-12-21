using BancoAulaFinal.API.Data;
using BancoAulaFinal.API.Models.Entidades;
using BancoAulaFinal.API.Models.Enums;
using BancoAulaFinal.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BancoAulaFinal.API.Repositories;

public class TransacaoRepository : ITransacaoRepository
{
    private readonly BancoContext _context;

    public TransacaoRepository(BancoContext context) => _context = context;

    public async Task AdicionarAsync(Transacao transacao)
    {
        _context.Transacoes.Add(transacao);
        await _context.SaveChangesAsync();
    }

    public void AdicionarSemSalvar(Transacao transacao) =>
        _context.Transacoes.Add(transacao);

    public async Task<IEnumerable<Transacao>> ListarExtratoAsync(
        int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo)
    {
        var query = _context.Transacoes
            .AsNoTracking()
            .Where(t => t.ContaId == contaId);

        if (de.HasValue)
            query = query.Where(t => t.DataHora >= de.Value.Date);

        if (ate.HasValue)
        {
            var fimDoDia = ate.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(t => t.DataHora <= fimDoDia);
        }

        if (tipo.HasValue)
            query = query.Where(t => t.Tipo == tipo.Value);

        return await query
            .OrderByDescending(t => t.DataHora)
            .ThenByDescending(t => t.Id)
            .ToListAsync();
    }

    public async Task SalvarAlteracoesAsync() =>
        await _context.SaveChangesAsync();
}
