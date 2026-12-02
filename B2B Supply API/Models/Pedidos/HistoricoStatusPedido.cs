using System.ComponentModel.DataAnnotations;
using B2B_Supply_API.Models.Enums;

namespace B2B_Supply_API.Models.Pedidos;

public class HistoricoStatusPedido
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid PedidoId { get; set; }
    public Pedido? Pedido { get; set; }

    public StatusPedido StatusAnterior { get; set; }
    public StatusPedido StatusNovo { get; set; }

    [StringLength(300)]
    public string? Observacao { get; set; }

    public DateTime RegistradoEm { get; set; } = DateTime.UtcNow;
}
