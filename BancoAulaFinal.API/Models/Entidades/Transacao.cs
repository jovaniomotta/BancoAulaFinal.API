using BancoAulaFinal.API.Models.Enums;

namespace BancoAulaFinal.API.Models.Entidades;

public class Transacao
{
    public int Id { get; set; }
    public int ContaId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public TipoTransacao Tipo { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataHora { get; set; } = DateTime.Now;

    public Conta Conta { get; set; } = null!;
}
