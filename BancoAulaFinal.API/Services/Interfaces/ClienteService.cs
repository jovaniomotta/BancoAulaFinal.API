using BancoAulaFinal.API.Dtos;
using BancoAulaFinal.API.Models.Entidades;
using BancoAulaFinal.API.Repositories.Interfaces;
using BancoAulaFinal.API.Services.Interfaces;

namespace BancoAulaFinal.API.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repository;

    public ClienteService(IClienteRepository repository) => _repository = repository;

    public async Task<IEnumerable<ClienteResponseDto>> ListarClientesAsync()
    {
        var clientes = await _repository.ListarTodosAsync();
        return clientes.Select(c => new ClienteResponseDto(c.Id, c.Nome, c.Cpf, c.Email, c.Cidade));
    }

    public async Task<ClienteResponseDto> BuscarClientePorIdAsync(int id)
    {
        var cliente = await _repository.BuscarPorIdAsync(id)
            ?? throw new KeyNotFoundException("Cliente não encontrado.");

        return new ClienteResponseDto(cliente.Id, cliente.Nome, cliente.Cpf, cliente.Email, cliente.Cidade);
    }

    public async Task<ClienteResponseDto> CadastrarClienteAsync(CadastrarClienteDto dto)
    {
        if (await _repository.BuscarPorCpfAsync(dto.Cpf) is not null)
            throw new InvalidOperationException("Já existe um cliente cadastrado com este CPF.");

        var cliente = new Cliente
        {
            Nome = dto.Nome,
            Cpf = dto.Cpf,
            Email = dto.Email,
            Cidade = dto.Cidade
        };

        await _repository.CadastrarAsync(cliente);
        return new ClienteResponseDto(cliente.Id, cliente.Nome, cliente.Cpf, cliente.Email, cliente.Cidade);
    }

    public async Task AtualizarClienteAsync(int id, AtualizarClienteDto dto)
    {
        var cliente = await _repository.BuscarPorIdAsync(id)
            ?? throw new KeyNotFoundException("Cliente não encontrado.");

        var clienteExistente = await _repository.BuscarPorCpfAsync(dto.Cpf);
        if (clienteExistente is not null && clienteExistente.Id != id)
            throw new InvalidOperationException("Este CPF já pertence a outro cliente.");

        cliente.Nome = dto.Nome;
        cliente.Cpf = dto.Cpf;
        cliente.Email = dto.Email;
        cliente.Cidade = dto.Cidade;

        await _repository.AtualizarAsync(cliente);
    }

    public async Task RemoverClienteAsync(int id)
    {
        var cliente = await _repository.BuscarPorIdAsync(id)
            ?? throw new KeyNotFoundException("Cliente não encontrado.");

        if (await _repository.VerificarVinculosAsync(id))
            throw new InvalidOperationException("Não é possível remover cliente com contas ou empréstimos vinculados.");

        await _repository.RemoverAsync(cliente);
    }
}
