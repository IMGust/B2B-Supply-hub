using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using B2B_Supply_API.Models.Fornecedores;
using B2B_Supply_API.Models.Pedidos;

namespace B2B_Supply_API.Models.Catalogo;

public class ItemCatalogo
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid FornecedorId { get; set; }

    public Fornecedor? Fornecedor { get; set; }

    [Required]
    public Guid CategoriaItemId { get; set; }

    public CategoriaItem? CategoriaItem { get; set; }

    [Required(ErrorMessage = "O SKU é obrigatório.")]
    [StringLength(50)]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "O nome do item é obrigatório.")]
    [StringLength(160)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A unidade de medida é obrigatória.")]
    [StringLength(20)]
    public string UnidadeMedida { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "O preço unitário deve ser maior que zero.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal PrecoUnitario { get; private set; }

    public bool Ativo { get; set; } = true;

    public ICollection<ItemCatalogoTag> Tags { get; set; } = new List<ItemCatalogoTag>();
    public ICollection<ItemPedido> ItensPedido { get; set; } = new List<ItemPedido>();

    public ItemCatalogo() { }

    public ItemCatalogo(decimal precoUnitario)
    {
        AtualizarPreco(precoUnitario);
    }

    public void AtualizarPreco(decimal novoPreco)
    {
        if (novoPreco <= 0)
            throw new ArgumentOutOfRangeException(nameof(novoPreco), "O preço unitário deve ser maior que zero.");

        PrecoUnitario = novoPreco;
    }
}
