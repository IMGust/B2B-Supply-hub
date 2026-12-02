namespace B2B_Supply_API.Models.Catalogo;

public class ItemCatalogoTag
{
    public Guid ItemCatalogoId { get; set; }
    public ItemCatalogo? ItemCatalogo { get; set; }

    public Guid TagItemId { get; set; }
    public TagItem? TagItem { get; set; }

    public DateTime AdicionadoEm { get; set; } = DateTime.UtcNow;
}
