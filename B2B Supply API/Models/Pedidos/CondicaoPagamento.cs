using System.ComponentModel.DataAnnotations;

namespace B2B_Supply_API.Models.Pedidos;

public class CondicaoPagamento
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "A descrição da condição de pagamento é obrigatória.")]
    [StringLength(120)]
    public string Descricao { get; set; } = string.Empty;

    [Range(1, 60, ErrorMessage = "A quantidade de parcelas deve estar entre 1 e 60.")]
    public int QuantidadeParcelas { get; set; } = 1;

    [Range(0, 365, ErrorMessage = "O prazo em dias deve estar entre 0 e 365.")]
    public int PrazoDiasPrimeiraParcela { get; set; } = 30;

    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
