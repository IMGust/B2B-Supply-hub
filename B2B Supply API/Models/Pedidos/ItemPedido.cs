using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using B2B_Supply_API.Models.Catalogo;

namespace B2B_Supply_API.Models.Pedidos;

public class ItemPedido
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid PedidoId { get; set; }
    public Pedido? Pedido { get; set; }

    [Required]
    public Guid ItemCatalogoId { get; set; }
    public ItemCatalogo? ItemCatalogo { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero.")]
    [Column(TypeName = "decimal(18,3)")]
    public decimal Quantidade { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "O preço unitário deve ser maior que zero.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal PrecoUnitarioSnapshot { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Subtotal { get; private set; }

    public decimal CalcularSubtotal()
    {
        if (Quantidade <= 0 || PrecoUnitarioSnapshot <= 0)
            throw new InvalidOperationException("Quantidade e preço unitário devem ser maiores que zero.");

        Subtotal = Math.Round(Quantidade * PrecoUnitarioSnapshot, 2, MidpointRounding.AwayFromZero);
        return Subtotal;
    }
}
