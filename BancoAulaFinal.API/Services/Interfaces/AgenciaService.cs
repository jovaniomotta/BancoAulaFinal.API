using BancoAulaFinal.API.Dtos;
using BancoAulaFinal.API.Models.Entidades;
using BancoAulaFinal.API.Repositories.Interfaces;
using BancoAulaFinal.API.Services.Interfaces;

namespace BancoAulaFinal.API.Services;

public class AgenciaService : IAgenciaService
{
    private readonly IAgenciaRepository _repository;

    public AgenciaService(IAgenciaRepository repository) => _repository = repository;

    public async Task<IEnumerable<AgenciaResponseDto>> ListarAgenciasAsync()
    {
        var agencias = await _repository.ListarTodasAsync();
        return agencias.Select(a => new AgenciaResponseDto(a.Id, a.Nome, a.Cidade));
    }

    public async Task<AgenciaResponseDto> BuscarAgenciaPorIdAsync(int id)
    {
        var agencia = await _repository.BuscarPorIdAsync(id)
            ?? throw new KeyNotFoundException("Agência não encontrada.");

        return new AgenciaResponseDto(agencia.Id, agencia.Nome, agencia.Cidade);
    }

    public async Task<AgenciaResponseDto> CadastrarAgenciaAsync(CadastrarAgenciaDto dto)
    {
        var agencia = new Agencia
        {
            Nome = dto.Nome,
            Cidade = dto.Cidade
        };

        await _repository.CadastrarAsync(agencia);
        return new AgenciaResponseDto(agencia.Id, agencia.Nome, agencia.Cidade);
    }

    public async Task AtualizarAgenciaAsync(int id, AtualizarAgenciaDto dto)
    {
        var agencia = await _repository.BuscarPorIdAsync(id)
            ?? throw new KeyNotFoundException("Agência não encontrada.");

        agencia.Nome = dto.Nome;
        agencia.Cidade = dto.Cidade;

        await _repository.AtualizarAsync(agencia);
    }

    public async Task RemoverAgenciaAsync(int id)
    {
        var agencia = await _repository.BuscarPorIdAsync(id)
            ?? throw new KeyNotFoundException("Agência não encontrada.");

        if (await _repository.VerificarContasVinculadasAsync(id))
            throw new InvalidOperationException("Não é possível remover uma agência que possui contas vinculadas.");

        await _repository.RemoverAsync(agencia);
    }
}
