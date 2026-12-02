using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using B2B_Supply_API.Models.Enums;
using B2B_Supply_API.Models.Financeiro;
using B2B_Supply_API.Models.Fornecedores;
using B2B_Supply_API.Models.Usuarios;

namespace B2B_Supply_API.Models.Pedidos;

public class Pedido
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "O número do pedido é obrigatório.")]
    [StringLength(40)]
    public string NumeroPedido { get; set; } = string.Empty;

    [Required]
    public Guid FornecedorId { get; set; }
    public Fornecedor? Fornecedor { get; set; }

    [Required]
    public Guid CompradorId { get; set; }
    public Comprador? Comprador { get; set; }

    [Required]
    public Guid CondicaoPagamentoId { get; set; }
    public CondicaoPagamento? CondicaoPagamento { get; set; }

    public StatusPedido Status { get; private set; } = StatusPedido.Rascunho;

    [Column(TypeName = "decimal(18,2)")]
    public decimal ValorTotal { get; private set; }

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
    public ICollection<HistoricoStatusPedido> HistoricoStatus { get; set; } = new List<HistoricoStatusPedido>();
    public AprovacaoPedido? Aprovacao { get; set; }
    public CompromissoFinanceiro? CompromissoFinanceiro { get; set; }

    public void AdicionarItem(ItemPedido item)
    {
        if (Status != StatusPedido.Rascunho && Status != StatusPedido.DevolvidoParaAjuste)
            throw new InvalidOperationException("Só é possível alterar itens de pedidos em rascunho ou devolvidos para ajuste.");

        item.PedidoId = Id;
        item.CalcularSubtotal();
        Itens.Add(item);
        RecalcularTotal();
    }

    public void RecalcularTotal()
    {
        ValorTotal = Itens.Sum(i => i.Subtotal);
    }

    public void SubmeterAprovacao()
    {
        if (Status != StatusPedido.Rascunho && Status != StatusPedido.DevolvidoParaAjuste)
            throw new InvalidOperationException("Apenas pedidos em rascunho ou devolvidos para ajuste podem ser submetidos à aprovação.");

        if (Itens.Count == 0)
            throw new InvalidOperationException("O pedido deve possuir ao menos um item antes de ser submetido à aprovação.");

        RecalcularTotal();
        if (ValorTotal <= 0)
            throw new InvalidOperationException("O valor total do pedido deve ser maior que zero.");

        var anterior = Status;
        Status = StatusPedido.AguardandoAprovacao;

        HistoricoStatus.Add(new HistoricoStatusPedido
        {
            PedidoId = Id,
            StatusAnterior = anterior,
            StatusNovo = Status,
            Observacao = "Pedido submetido para aprovação.",
            RegistradoEm = DateTime.UtcNow
        });
    }

    public CompromissoFinanceiro AprovarUnicaVez(Aprovador aprovador, string? justificativa = null)
    {
        if (Status == StatusPedido.Aprovado || Aprovacao is { Aprovado: true } || CompromissoFinanceiro is not null)
            throw new InvalidOperationException("Este pedido já foi aprovado anteriormente e não pode ser liberado novamente.");

        if (Status != StatusPedido.AguardandoAprovacao)
            throw new InvalidOperationException("Apenas pedidos aguardando aprovação podem ser aprovados.");

        if (!aprovador.PodeAprovar(ValorTotal))
            throw new InvalidOperationException("Aprovador não autorizado ou valor total acima do limite de alçada.");

        var anterior = Status;
        Status = StatusPedido.Aprovado;

        Aprovacao = new AprovacaoPedido
        {
            PedidoId = Id,
            AprovadorId = aprovador.Id,
            Aprovado = true,
            Justificativa = justificativa ?? "Aprovado dentro da alçada.",
            DataDecisao = DateTime.UtcNow
        };

        HistoricoStatus.Add(new HistoricoStatusPedido
        {
            PedidoId = Id,
            StatusAnterior = anterior,
            StatusNovo = Status,
            Observacao = $"Pedido aprovado por {aprovador.Nome}.",
            RegistradoEm = DateTime.UtcNow
        });

        var compromisso = new CompromissoFinanceiro
        {
            PedidoId = Id,
            FornecedorId = FornecedorId,
            ValorTotal = ValorTotal,
            GeradoEm = DateTime.UtcNow
        };

        if (CondicaoPagamento is not null)
            compromisso.GerarParcelas(CondicaoPagamento);

        CompromissoFinanceiro = compromisso;
        return compromisso;
    }

    public void Rejeitar(Aprovador aprovador, string motivo, bool devolverParaAjuste = false)
    {
        if (Status != StatusPedido.AguardandoAprovacao)
            throw new InvalidOperationException("Apenas pedidos aguardando aprovação podem ser rejeitados ou devolvidos.");

        if (string.IsNullOrWhiteSpace(motivo))
            throw new ArgumentException("O motivo da rejeição/devolução é obrigatório.", nameof(motivo));

        var anterior = Status;
        Status = devolverParaAjuste ? StatusPedido.DevolvidoParaAjuste : StatusPedido.Rejeitado;

        if (!devolverParaAjuste)
        {
            Aprovacao = new AprovacaoPedido
            {
                PedidoId = Id,
                AprovadorId = aprovador.Id,
                Aprovado = false,
                Justificativa = motivo,
                DataDecisao = DateTime.UtcNow
            };
        }

        HistoricoStatus.Add(new HistoricoStatusPedido
        {
            PedidoId = Id,
            StatusAnterior = anterior,
            StatusNovo = Status,
            Observacao = motivo,
            RegistradoEm = DateTime.UtcNow
        });
    }
}
