using System.ComponentModel.DataAnnotations;
using B2B_Supply_API.Models.Fornecedores;

namespace B2B_Supply_API.Models.Localizacao;

public class Endereco
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "O CEP é obrigatório.")]
    [StringLength(9)]
    public string Cep { get; set; } = string.Empty;

    [Required(ErrorMessage = "O logradouro é obrigatório.")]
    [StringLength(200)]
    public string Logradouro { get; set; } = string.Empty;

    [Required(ErrorMessage = "O número é obrigatório.")]
    [StringLength(20)]
    public string Numero { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Complemento { get; set; }

    [Required(ErrorMessage = "O bairro é obrigatório.")]
    [StringLength(100)]
    public string Bairro { get; set; } = string.Empty;

    [Required]
    public Guid MunicipioId { get; set; }

    public Municipio? Municipio { get; set; }

    public Fornecedor? Fornecedor { get; set; }
}
