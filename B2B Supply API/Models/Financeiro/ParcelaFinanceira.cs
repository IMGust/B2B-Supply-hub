using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace B2B_Supply_API.Models.Financeiro;

public class ParcelaFinanceira
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid CompromissoFinanceiroId { get; set; }
    public CompromissoFinanceiro? CompromissoFinanceiro { get; set; }

    [Range(1, 60)]
    public int NumeroParcela { get; set; }

    [Range(0.01, double.MaxValue)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Valor { get; set; }

    public DateTime DataVencimento { get; set; }

    public bool Paga { get; set; }
}
