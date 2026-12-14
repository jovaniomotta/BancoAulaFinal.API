using System.Collections.Generic;
using System.Threading.Tasks;
using BancoAulaFinal.API.Models.Entidades;

namespace BancoAulaFinal.API.Repositories.Interfaces;

public interface IClienteRepository
{
    Task<IEnumerable<Cliente>> ListarTodosAsync();
    Task<Cliente?> BuscarPorIdAsync(int id);
    Task<Cliente?> BuscarPorCpfAsync(string cpf);
    Task<bool> VerificarVinculosAsync(int id);
    Task CadastrarAsync(Cliente cliente);
    Task AtualizarAsync(Cliente cliente);
    Task RemoverAsync(Cliente cliente);
}
