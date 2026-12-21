using BancoAulaFinal.API.Models.Entidades;
using BancoAulaFinal.API.Models.Enums;

namespace BancoAulaFinal.API.Repositories.Interfaces;

public interface IContaRepository
{
    Task<IEnumerable<Conta>> ListarComFiltrosAsync(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa);
    Task<Conta?> BuscarPorIdComDetalhesAsync(int id);
    Task<Conta?> BuscarPorIdParaEncerramentoAsync(int id);
    Task<bool> VerificarNumeroExisteAsync(string numero);
    Task CadastrarAsync(Conta conta);
    Task AtualizarAsync(Conta conta);
    Task<Conta?> BuscarPorIdParaMovimentacaoAsync(int id);

}
