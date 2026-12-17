using BancoAulaFinal.API.Models.Entidades;
using BancoAulaFinal.API.Models.Enums;

namespace BancoAulaFinal.API.Repositories.Interfaces;

public interface ITransacaoRepository
{
    Task AdicionarAsync(Transacao transacao);
    void AdicionarSemSalvar(Transacao transacao);
    Task<IEnumerable<Transacao>> ListarExtratoAsync(int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo);
    Task SalvarAlteracoesAsync();
}
