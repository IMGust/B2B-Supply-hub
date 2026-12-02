using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using B2B_Supply_API.Models.Pedidos;

namespace B2B_Supply_API.Models.Usuarios;

public class Aprovador : Usuario
{
    [Required(ErrorMessage = "O cargo é obrigatório.")]
    [StringLength(100)]
    public string Cargo { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "O limite de alçada não pode ser negativo.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal LimiteAlcada { get; set; }

    public ICollection<AprovacaoPedido> Aprovacoes { get; set; } = new List<AprovacaoPedido>();

    public bool PodeAprovar(decimal valor)
    {
        return Ativo && valor > 0 && valor <= LimiteAlcada;
    }
}
