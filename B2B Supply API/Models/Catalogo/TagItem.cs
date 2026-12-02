using System.ComponentModel.DataAnnotations;

namespace B2B_Supply_API.Models.Catalogo;

public class TagItem
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "O nome da tag é obrigatório.")]
    [StringLength(60)]
    public string Nome { get; set; } = string.Empty;

    public ICollection<ItemCatalogoTag> ItensCatalogo { get; set; } = new List<ItemCatalogoTag>();
}
