using BancoAulaFinal.API.Dtos;
using BancoAulaFinal.API.Models.Entidades;
using BancoAulaFinal.API.Models.Enums;
using BancoAulaFinal.API.Repositories.Interfaces;
using BancoAulaFinal.API.Services.Interfaces;

namespace BancoAulaFinal.API.Services;

public class EmprestimoService : IEmprestimoService
{
    private const decimal TaxaJurosPadrao = 0.02m;

    private readonly IEmprestimoRepository _emprestimoRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IContaRepository _contaRepository;
    private readonly ITransacaoRepository _transacaoRepository;

    public EmprestimoService(
        IEmprestimoRepository emprestimoRepository,
        IClienteRepository clienteRepository,
        IContaRepository contaRepository,
        ITransacaoRepository transacaoRepository)
    {
        _emprestimoRepository = emprestimoRepository;
        _clienteRepository = clienteRepository;
        _contaRepository = contaRepository;
        _transacaoRepository = transacaoRepository;
    }

    public async Task<EmprestimoDetalheDto> SolicitarEmprestimoAsync(SolicitarEmprestimoDto dto)
    {
     
        if (dto.ValorSolicitado < 500m || dto.ValorSolicitado > 50000m)
            throw new ArgumentOutOfRangeException(nameof(dto.ValorSolicitado),
                "O valor solicitado deve estar entre R$ 500,00 e R$ 50.000,00.");

        if (dto.QuantidadeParcelas < 6 || dto.QuantidadeParcelas > 48)
            throw new ArgumentOutOfRangeException(nameof(dto.QuantidadeParcelas),
                "A quantidade de parcelas deve estar entre 6 e 48.");

        var cliente = await _clienteRepository.BuscarPorIdAsync(dto.ClienteId)
            ?? throw new KeyNotFoundException("Cliente não encontrado.");

        var conta = await _contaRepository.BuscarPorIdParaMovimentacaoAsync(dto.ContaId)
            ?? throw new KeyNotFoundException("Conta não encontrada.");


        if (conta.ClienteId != cliente.Id || !conta.Ativa)
            throw new ArgumentException("A conta informada deve pertencer ao cliente e estar ativa.");

        var saldoTotalCliente = await _emprestimoRepository.SomarSaldoContasAtivasClienteAsync(cliente.Id);
        var minimoExigido = dto.ValorSolicitado * 0.10m;
        var agora = DateTime.Now;

        var emprestimo = new Emprestimo
        {
            ClienteId = cliente.Id,
            ContaId = conta.Id,
            ValorSolicitado = dto.ValorSolicitado,
            TaxaJurosMensal = TaxaJurosPadrao,
            QuantidadeParcelas = dto.QuantidadeParcelas,
            DataSolicitacao = agora
        };

        if (saldoTotalCliente < minimoExigido)
        {
            emprestimo.Status = StatusEmprestimo.Recusado;
            emprestimo.MotivoRecusa = $"Saldo total em contas ativas (R$ {saldoTotalCliente:F2}) inferior a 10% do valor solicitado (R$ {minimoExigido:F2}).";

            _emprestimoRepository.AdicionarSemSalvar(emprestimo);
            await _emprestimoRepository.SalvarAlteracoesAsync();

            return MapearDetalhe(emprestimo);
        }


        emprestimo.Status = StatusEmprestimo.Aprovado;
        var valorParcela = CalcularTabelaPrice(dto.ValorSolicitado, TaxaJurosPadrao, dto.QuantidadeParcelas);

        for (int i = 1; i <= dto.QuantidadeParcelas; i++)
        {
            emprestimo.Parcelas.Add(new Parcela
            {
                Numero = i,
                Valor = valorParcela,
                DataVencimento = agora.AddMonths(i),
                Status = StatusParcela.Pendente
            });
        }

        conta.Saldo += dto.ValorSolicitado;

        var transacao = new Transacao
        {
            ContaId = conta.Id,
            Descricao = $"Crédito de empréstimo aprovado ({dto.QuantidadeParcelas}x)",
            Tipo = TipoTransacao.Emprestimo,
            Valor = dto.ValorSolicitado,
            DataHora = agora
        };

        _emprestimoRepository.AdicionarSemSalvar(emprestimo);
        _transacaoRepository.AdicionarSemSalvar(transacao);
        await _emprestimoRepository.SalvarAlteracoesAsync();

        return MapearDetalhe(emprestimo);
    }

    public async Task<IEnumerable<EmprestimoResumoDto>> ListarEmprestimosAsync(int? clienteId, StatusEmprestimo? status)
    {
        var lista = await _emprestimoRepository.ListarComFiltrosAsync(clienteId, status);
        return lista.Select(e => new EmprestimoResumoDto(
            e.Id, e.ClienteId, e.ContaId, e.ValorSolicitado, e.TaxaJurosMensal,
            e.QuantidadeParcelas, e.Status, e.MotivoRecusa, e.DataSolicitacao));
    }

    public async Task<EmprestimoDetalheDto> BuscarEmprestimoPorIdAsync(int id)
    {
        var emprestimo = await _emprestimoRepository.BuscarPorIdComParcelasAsync(id)
            ?? throw new KeyNotFoundException("Empréstimo não encontrado.");

        return MapearDetalhe(emprestimo);
    }

    public async Task<ParcelaResponseDto> PagarParcelaAsync(int emprestimoId, int numeroParcela)
    {
        var emprestimo = await _emprestimoRepository.BuscarPorIdComParcelasAsync(emprestimoId)
            ?? throw new KeyNotFoundException("Empréstimo não encontrado.");

        if (emprestimo.Status == StatusEmprestimo.Recusado)
            throw new ArgumentException("Não é possível pagar parcelas de um empréstimo recusado.");

        var parcela = emprestimo.Parcelas.FirstOrDefault(p => p.Numero == numeroParcela)
            ?? throw new KeyNotFoundException($"Parcela {numeroParcela} não encontrada para este empréstimo.");

        if (parcela.Status == StatusParcela.Paga)
            throw new ArgumentException("Esta parcela já está paga.");

        if (emprestimo.Parcelas.Any(p => p.Numero < numeroParcela && p.Status == StatusParcela.Pendente))
            throw new ArgumentException("As parcelas devem ser pagas em ordem. Existe parcela anterior pendente.");

        if (!emprestimo.Conta.Ativa)
            throw new ArgumentException("A conta vinculada ao empréstimo está inativa.");

        if (emprestimo.Conta.Saldo < parcela.Valor)
            throw new ArgumentException("Saldo insuficiente.");

        var agora = DateTime.Now;
        emprestimo.Conta.Saldo -= parcela.Valor;
        parcela.Status = StatusParcela.Paga;
        parcela.DataPagamento = agora;

        if (emprestimo.Parcelas.All(p => p.Status == StatusParcela.Paga))
            emprestimo.Status = StatusEmprestimo.Quitado;

        var transacao = new Transacao
        {
            ContaId = emprestimo.ContaId,
            Descricao = $"Pagamento da parcela {parcela.Numero}/{emprestimo.QuantidadeParcelas} do empréstimo #{emprestimo.Id}",
            Tipo = TipoTransacao.PagamentoParcela,
            Valor = parcela.Valor,
            DataHora = agora
        };

        _transacaoRepository.AdicionarSemSalvar(transacao);
        await _emprestimoRepository.SalvarAlteracoesAsync();

        return new ParcelaResponseDto(
            parcela.Id, parcela.Numero, parcela.Valor,
            parcela.DataVencimento, parcela.Status, parcela.DataPagamento);
    }

    private static decimal CalcularTabelaPrice(decimal valor, decimal taxaMensal, int parcelas)
    {
        double v = (double)valor;
        double i = (double)taxaMensal;
        double fator = Math.Pow(1 + i, -parcelas);
        double pmt = v * i / (1 - fator);
        return Math.Round((decimal)pmt, 2, MidpointRounding.AwayFromZero);
    }

    private static EmprestimoDetalheDto MapearDetalhe(Emprestimo e)
    {
        var parcelasDto = e.Parcelas
            .OrderBy(p => p.Numero)
            .Select(p => new ParcelaResponseDto(p.Id, p.Numero, p.Valor, p.DataVencimento, p.Status, p.DataPagamento))
            .ToList();

        var totalAPagar = parcelasDto.Sum(p => p.Valor);

        return new EmprestimoDetalheDto(
            e.Id, e.ClienteId, e.ContaId, e.ValorSolicitado, e.TaxaJurosMensal,
            e.QuantidadeParcelas, e.Status, e.MotivoRecusa, e.DataSolicitacao,
            totalAPagar, parcelasDto);
    }
}
