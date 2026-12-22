using BancoAulaFinal.API.Models.Entidades;
using BancoAulaFinal.API.Models.Enums;

namespace BancoAulaFinal.API.Repositories.Interfaces;

public interface IEmprestimoRepository
{
    Task<decimal> SomarSaldoContasAtivasClienteAsync(int clienteId);
    void AdicionarSemSalvar(Emprestimo emprestimo);
    Task<IEnumerable<Emprestimo>> ListarComFiltrosAsync(int? clienteId, StatusEmprestimo? status);
    Task<Emprestimo?> BuscarPorIdComParcelasAsync(int id);
    Task SalvarAlteracoesAsync();
}
