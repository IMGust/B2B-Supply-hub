using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using B2B_Supply_API.Models.Enums;
using B2B_Supply_API.Models.Fornecedores;
using B2B_Supply_API.Models.Pedidos;

namespace B2B_Supply_API.Models.Financeiro;

public class CompromissoFinanceiro
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid PedidoId { get; set; }
    public Pedido? Pedido { get; set; }

    [Required]
    public Guid FornecedorId { get; set; }
    public Fornecedor? Fornecedor { get; set; }

    [Range(0.01, double.MaxValue)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal ValorTotal { get; set; }

    public StatusCompromisso Status { get; set; } = StatusCompromisso.Comprometido;

    public DateTime GeradoEm { get; set; } = DateTime.UtcNow;

    public ICollection<ParcelaFinanceira> Parcelas { get; set; } = new List<ParcelaFinanceira>();

    public void GerarParcelas(CondicaoPagamento condicao)
    {
        if (Parcelas.Count > 0)
            throw new InvalidOperationException("As parcelas deste compromisso já foram geradas.");

        if (condicao.QuantidadeParcelas <= 0)
            throw new ArgumentOutOfRangeException(nameof(condicao), "A quantidade de parcelas deve ser maior que zero.");

        var valorBase = Math.Floor((ValorTotal / condicao.QuantidadeParcelas) * 100) / 100;
        var diferenca = ValorTotal - (valorBase * condicao.QuantidadeParcelas);

        for (int i = 1; i <= condicao.QuantidadeParcelas; i++)
        {
            var valorParcela = i == condicao.QuantidadeParcelas ? valorBase + diferenca : valorBase;
            var dias = condicao.PrazoDiasPrimeiraParcela + ((i - 1) * 30);

            Parcelas.Add(new ParcelaFinanceira
            {
                CompromissoFinanceiroId = Id,
                NumeroParcela = i,
                Valor = valorParcela,
                DataVencimento = GeradoEm.Date.AddDays(dias),
                Paga = false
            });
        }
    }
}
