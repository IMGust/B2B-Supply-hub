using System.ComponentModel.DataAnnotations;
using B2B_Supply_API.Models.Fornecedores;
using B2B_Supply_API.Models.Pedidos;

namespace B2B_Supply_API.Models.Usuarios;

public class Comprador : Usuario
{
    [Required(ErrorMessage = "O departamento é obrigatório.")]
    [StringLength(100)]
    public string Departamento { get; set; } = string.Empty;

    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();

    public Pedido CriarPedido(
        string numeroPedido,
        Fornecedor fornecedor,
        CondicaoPagamento condicaoPagamento)
    {
        if (!Ativo)
            throw new InvalidOperationException("Comprador inativo não pode emitir pedidos.");

        if (fornecedor.StatusQualificacao != Enums.StatusQualificacao.Qualificado)
            throw new InvalidOperationException("Não é possível emitir pedido para um fornecedor não qualificado.");

        var pedido = new Pedido
        {
            NumeroPedido = numeroPedido,
            FornecedorId = fornecedor.Id,
            Fornecedor = fornecedor,
            CompradorId = Id,
            Comprador = this,
            CondicaoPagamentoId = condicaoPagamento.Id,
            CondicaoPagamento = condicaoPagamento
        };

        Pedidos.Add(pedido);
        return pedido;
    }
}
