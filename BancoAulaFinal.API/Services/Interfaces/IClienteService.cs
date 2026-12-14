using BancoAulaFinal.API.Dtos;

namespace BancoAulaFinal.API.Services.Interfaces;

public interface IClienteService
{
    Task<IEnumerable<ClienteResponseDto>> ListarClientesAsync();
    Task<ClienteResponseDto> BuscarClientePorIdAsync(int id);
    Task<ClienteResponseDto> CadastrarClienteAsync(CadastrarClienteDto dto);
    Task AtualizarClienteAsync(int id, AtualizarClienteDto dto);
    Task RemoverClienteAsync(int id);
}
