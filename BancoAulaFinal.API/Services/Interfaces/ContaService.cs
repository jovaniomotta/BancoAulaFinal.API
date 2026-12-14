using BancoAulaFinal.API.Dtos;
using BancoAulaFinal.API.Models.Entidades;
using BancoAulaFinal.API.Models.Enums;
using BancoAulaFinal.API.Repositories.Interfaces;
using BancoAulaFinal.API.Services.Interfaces;

namespace BancoAulaFinal.API.Services;

public class ContaService : IContaService
{
    private readonly IContaRepository _contaRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IAgenciaRepository _agenciaRepository;

    public ContaService(
        IContaRepository contaRepository,
        IClienteRepository clienteRepository,
        IAgenciaRepository agenciaRepository)
    {
        _contaRepository = contaRepository;
        _clienteRepository = clienteRepository;
        _agenciaRepository = agenciaRepository;
    }

    public async Task<IEnumerable<ContaResumoDto>> ListarContasAsync(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa)
    {
        var contas = await _contaRepository.ListarComFiltrosAsync(clienteId, agenciaId, tipo, ativa);
        return contas.Select(c => new ContaResumoDto(c.Id, c.Numero, c.Tipo, c.Saldo, c.Ativa, c.ClienteId, c.AgenciaId));
    }

    public async Task<ContaDetalheDto> BuscarContaPorIdAsync(int id)
    {
        var conta = await _contaRepository.BuscarPorIdComDetalhesAsync(id)
            ?? throw new KeyNotFoundException("Conta não encontrada.");

        return new ContaDetalheDto(
            conta.Id,
            conta.Numero,
            conta.Tipo,
            conta.Saldo,
            conta.Ativa,
            new ClienteResponseDto(conta.Cliente.Id, conta.Cliente.Nome, conta.Cliente.Cpf, conta.Cliente.Email, conta.Cliente.Cidade),
            new AgenciaResponseDto(conta.Agencia.Id, conta.Agencia.Nome, conta.Agencia.Cidade)
        );
    }

    public async Task<ContaResumoDto> AbrirContaAsync(AbrirContaDto dto)
    {
        if (await _clienteRepository.BuscarPorIdAsync(dto.ClienteId) is null)
            throw new KeyNotFoundException("Cliente não encontrado.");

        if (await _agenciaRepository.BuscarPorIdAsync(dto.AgenciaId) is null)
            throw new KeyNotFoundException("Agência não encontrada.");

        if (await _contaRepository.VerificarNumeroExisteAsync(dto.Numero))
            throw new InvalidOperationException("Já existe uma conta cadastrada com este número.");

        var conta = new Conta
        {
            ClienteId = dto.ClienteId,
            AgenciaId = dto.AgenciaId,
            Numero = dto.Numero,
            Tipo = dto.Tipo,
            Saldo = 0m,
            Ativa = true
        };

        await _contaRepository.CadastrarAsync(conta);
        return new ContaResumoDto(conta.Id, conta.Numero, conta.Tipo, conta.Saldo, conta.Ativa, conta.ClienteId, conta.AgenciaId);
    }

    public async Task EncerrarContaAsync(int id)
    {
        var conta = await _contaRepository.BuscarPorIdParaEncerramentoAsync(id)
            ?? throw new KeyNotFoundException("Conta não encontrada.");

        if (!conta.Ativa)
            throw new ArgumentException("A conta já se encontra encerrada.");

        if (conta.Saldo != 0m)
            throw new ArgumentException("Não é possível encerrar uma conta com saldo diferente de zero.");

       // if (conta.Emprestimos.Any(e => e.Status == StatusEmprestimo.Aprovado))
           // throw new ArgumentException("Não é possível encerrar uma conta com empréstimo aprovado em aberto.");

       // if (conta.Cartoes.Any(c => c.Status == StatusCartao.Ativo))
           // throw new ArgumentException("Não é possível encerrar uma conta com cartão ativo vinculado.");

       // conta.Ativa = false;
        //await _contaRepository.AtualizarAsync(conta);
    }
}
