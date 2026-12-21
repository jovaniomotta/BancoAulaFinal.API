using BancoAulaFinal.API.Data;
using BancoAulaFinal.API.Models.Entidades;
using BancoAulaFinal.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BancoAulaFinal.API.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly BancoContext _context;

    public ClienteRepository(BancoContext context) => _context = context;

    public async Task<IEnumerable<Cliente>> ListarTodosAsync() =>
        await _context.Clientes.AsNoTracking().ToListAsync();

    public async Task<Cliente?> BuscarPorIdAsync(int id) =>
        await _context.Clientes.FindAsync(id);

    public async Task<Cliente?> BuscarPorCpfAsync(string cpf) =>
        await _context.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.Cpf == cpf);

    public async Task<bool> VerificarVinculosAsync(int id) =>
        await _context.Contas.AnyAsync(c => c.ClienteId == id) ;
       /* || await _context.Emprestimos.AnyAsync(e => e.ClienteId == id);*/

    public async Task CadastrarAsync(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Cliente cliente)
    {
        _context.Clientes.Update(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Cliente cliente)
    {
        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();
    }
}
