using System.Collections.Generic;
using System.Threading.Tasks;
using BancoAulaFinal.API.Data;
using BancoAulaFinal.API.Models.Entidades;
using BancoAulaFinal.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BancoAulaFinal.API.Repositories;

public class ClienteRepositorio : IClienteRepository
{
    private readonly BancoContext _contexto;

    public ClienteRepositorio(BancoContext contexto) => _contexto = contexto;

    public async Task<IEnumerable<Cliente>> ListarTodosAsync() =>
        await _contexto.Clientes.AsNoTracking().ToListAsync();

    public async Task<Cliente?> BuscarPorIdAsync(int id) =>
        await _contexto.Clientes.FindAsync(id);

    public async Task<Cliente?> BuscarPorCpfAsync(string cpf) =>
        await _contexto.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.Cpf == cpf);

    public async Task<bool> VerificarVinculosAsync(int id) =>
        await _contexto.Contas.AnyAsync(c => c.ClienteId == id) ||
        await _contexto.Emprestimos.AnyAsync(e => e.ClienteId == id);

    public async Task CadastrarAsync(Cliente cliente)
    {
        _contexto.Clientes.Add(cliente);
        await _contexto.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Cliente cliente)
    {
        _contexto.Clientes.Update(cliente);
        await _contexto.SaveChangesAsync();
    }

    public async Task RemoverAsync(Cliente cliente)
    {
        _contexto.Clientes.Remove(cliente);
        await _contexto.SaveChangesAsync();
    }
}
