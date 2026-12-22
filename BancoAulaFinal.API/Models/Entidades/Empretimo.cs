using BancoAulaFinal.API.Models.Enums;

namespace BancoAulaFinal.API.Models.Entidades;

public class Emprestimo
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int ContaId { get; set; }
    public decimal ValorSolicitado { get; set; }
    public decimal TaxaJurosMensal { get; set; }
    public int QuantidadeParcelas { get; set; }
    public StatusEmprestimo Status { get; set; }
    public string? MotivoRecusa { get; set; }
    public DateTime DataSolicitacao { get; set; } = DateTime.Now;

    public Cliente Cliente { get; set; } = null!;
    public Conta Conta { get; set; } = null!;
    public ICollection<Parcela> Parcelas { get; set; } = new List<Parcela>();
}
