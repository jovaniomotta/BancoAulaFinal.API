using BancoAulaFinal.API.Dtos;
using BancoAulaFinal.API.Models.Entidades;
using BancoAulaFinal.API.Models.Enums;
using BancoAulaFinal.API.Repositories.Interfaces;
using BancoAulaFinal.API.Services.Interfaces;

namespace BancoAulaFinal.API.Services;

public class OperacaoBancariaService : IOperacaoBancariaService
{
    private readonly IContaRepository _contaRepository;
    private readonly ITransacaoRepository _transacaoRepository;

    public OperacaoBancariaService(
        IContaRepository contaRepository,
        ITransacaoRepository transacaoRepository)
    {
        _contaRepository = contaRepository;
        _transacaoRepository = transacaoRepository;
    }

    public async Task<TransacaoResponseDto> DepositarAsync(int contaId, MovimentacaoContaDto dto)
    {
        if (dto.Valor <= 0)
            throw new ArgumentException("O valor do depósito deve ser maior que zero.");

        var conta = await _contaRepository.BuscarPorIdParaMovimentacaoAsync(contaId)
            ?? throw new KeyNotFoundException("Conta não encontrada.");

        if (!conta.Ativa)
            throw new ArgumentException("Não é possível realizar depósito em uma conta inativa.");

        conta.Saldo += dto.Valor;

        var transacao = new Transacao
        {
            ContaId = conta.Id,
            Descricao = string.IsNullOrWhiteSpace(dto.Descricao) ? "Depósito em conta" : dto.Descricao,
            Tipo = TipoTransacao.Deposito,
            Valor = dto.Valor,
            DataHora = DateTime.Now
        };

        _transacaoRepository.AdicionarSemSalvar(transacao);
        await _transacaoRepository.SalvarAlteracoesAsync();

        return new TransacaoResponseDto(
            transacao.Id, transacao.ContaId, transacao.Descricao,
            transacao.Tipo, transacao.Valor, transacao.DataHora);
    }

    public async Task<TransacaoResponseDto> SacarAsync(int contaId, MovimentacaoContaDto dto)
    {
        if (dto.Valor <= 0)
            throw new ArgumentException("O valor do saque deve ser maior que zero.");

        var conta = await _contaRepository.BuscarPorIdParaMovimentacaoAsync(contaId)
            ?? throw new KeyNotFoundException("Conta não encontrada.");

        if (!conta.Ativa)
            throw new ArgumentException("Não é possível realizar saque em uma conta inativa.");

        if (conta.Saldo < dto.Valor)
            throw new ArgumentException("Saldo insuficiente.");

        conta.Saldo -= dto.Valor;

        var transacao = new Transacao
        {
            ContaId = conta.Id,
            Descricao = string.IsNullOrWhiteSpace(dto.Descricao) ? "Saque em conta" : dto.Descricao,
            Tipo = TipoTransacao.Saque,
            Valor = dto.Valor,
            DataHora = DateTime.Now
        };

        _transacaoRepository.AdicionarSemSalvar(transacao);
        await _transacaoRepository.SalvarAlteracoesAsync();

        return new TransacaoResponseDto(
            transacao.Id, transacao.ContaId, transacao.Descricao,
            transacao.Tipo, transacao.Valor, transacao.DataHora);
    }

    public async Task TransferirAsync(TransferenciaRequestDto dto)
    {
        if (dto.Valor <= 0)
            throw new ArgumentException("O valor da transferência deve ser maior que zero.");

        if (dto.ContaOrigemId == dto.ContaDestinoId)
            throw new ArgumentException("A conta de origem e a conta de destino devem ser diferentes.");

        var origem = await _contaRepository.BuscarPorIdParaMovimentacaoAsync(dto.ContaOrigemId)
            ?? throw new KeyNotFoundException("Conta de origem não encontrada.");

        var destino = await _contaRepository.BuscarPorIdParaMovimentacaoAsync(dto.ContaDestinoId)
            ?? throw new KeyNotFoundException("Conta de destino não encontrada.");

        if (!origem.Ativa || !destino.Ativa)
            throw new ArgumentException("Ambas as contas devem estar ativas para realizar transferência.");

        if (origem.Saldo < dto.Valor)
            throw new ArgumentException("Saldo insuficiente.");

        origem.Saldo -= dto.Valor;
        destino.Saldo += dto.Valor;

        var agora = DateTime.Now;
        var descBase = string.IsNullOrWhiteSpace(dto.Descricao) ? string.Empty : $" - {dto.Descricao}";

        var transacaoEnviada = new Transacao
        {
            ContaId = origem.Id,
            Descricao = $"Transferência enviada para conta {destino.Numero}{descBase}",
            Tipo = TipoTransacao.TransferenciaEnviada,
            Valor = dto.Valor,
            DataHora = agora
        };

        var transacaoRecebida = new Transacao
        {
            ContaId = destino.Id,
            Descricao = $"Transferência recebida da conta {origem.Numero}{descBase}",
            Tipo = TipoTransacao.TransferenciaRecebida,
            Valor = dto.Valor,
            DataHora = agora
        };

        _transacaoRepository.AdicionarSemSalvar(transacaoEnviada);
        _transacaoRepository.AdicionarSemSalvar(transacaoRecebida);
        await _transacaoRepository.SalvarAlteracoesAsync();
    }

    public async Task<ExtratoResponseDto> ConsultarExtratoAsync(
        int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo)
    {
        var conta = await _contaRepository.BuscarPorIdComDetalhesAsync(contaId)
            ?? throw new KeyNotFoundException("Conta não encontrada.");

        var transacoes = await _transacaoRepository.ListarExtratoAsync(contaId, de, ate, tipo);

        var listaDtos = transacoes.Select(t => new TransacaoResponseDto(
            t.Id, t.ContaId, t.Descricao, t.Tipo, t.Valor, t.DataHora));

        return new ExtratoResponseDto(conta.Id, conta.Numero, conta.Saldo, listaDtos);
    }
}
