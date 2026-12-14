using BancoAulaFinal.API.Dtos;

namespace BancoAulaFinal.API.Services.Interfaces;

public interface IAgenciaService
{
    Task<IEnumerable<AgenciaResponseDto>> ListarAgenciasAsync();
    Task<AgenciaResponseDto> BuscarAgenciaPorIdAsync(int id);
    Task<AgenciaResponseDto> CadastrarAgenciaAsync(CadastrarAgenciaDto dto);
    Task AtualizarAgenciaAsync(int id, AtualizarAgenciaDto dto);
    Task RemoverAgenciaAsync(int id);
}
