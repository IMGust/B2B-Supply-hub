using System.ComponentModel.DataAnnotations;

namespace B2B_Supply_API.Models.Localizacao;

public class Municipio
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "O código IBGE é obrigatório.")]
    [StringLength(10)]
    public string CodigoIbge { get; set; } = string.Empty;

    [Required(ErrorMessage = "O nome do município é obrigatório.")]
    [StringLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A UF é obrigatória.")]
    [StringLength(2, MinimumLength = 2)]
    public string Uf { get; set; } = string.Empty;

    public ICollection<Endereco> Enderecos { get; set; } = new List<Endereco>();
}
