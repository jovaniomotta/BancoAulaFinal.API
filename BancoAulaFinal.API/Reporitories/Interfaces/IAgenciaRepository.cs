using BancoAulaFinal.API.Models.Entidades;

namespace BancoAulaFinal.API.Repositories.Interfaces;

public interface IAgenciaRepository
{
    Task<IEnumerable<Agencia>> ListarTodasAsync();
    Task<Agencia?> BuscarPorIdAsync(int id);
    Task<bool> VerificarContasVinculadasAsync(int id);
    Task CadastrarAsync(Agencia agencia);
    Task AtualizarAsync(Agencia agencia);
    Task RemoverAsync(Agencia agencia);
}
