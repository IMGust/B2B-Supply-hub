using System.ComponentModel.DataAnnotations;

namespace B2B_Supply_API.Models.Catalogo;

public class CategoriaItem
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "O código da categoria é obrigatório.")]
    [StringLength(30)]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
    [StringLength(120)]
    public string Nome { get; set; } = string.Empty;

    public bool Ativa { get; set; } = true;

    public ICollection<ItemCatalogo> Itens { get; set; } = new List<ItemCatalogo>();
}
