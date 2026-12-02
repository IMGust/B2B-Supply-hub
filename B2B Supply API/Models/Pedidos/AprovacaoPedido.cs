using System.ComponentModel.DataAnnotations;
using B2B_Supply_API.Models.Usuarios;

namespace B2B_Supply_API.Models.Pedidos;

public class AprovacaoPedido
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid PedidoId { get; set; }
    public Pedido? Pedido { get; set; }

    [Required]
    public Guid AprovadorId { get; set; }
    public Aprovador? Aprovador { get; set; }

    public bool Aprovado { get; set; }

    [StringLength(400)]
    public string? Justificativa { get; set; }

    public DateTime DataDecisao { get; set; } = DateTime.UtcNow;
}
