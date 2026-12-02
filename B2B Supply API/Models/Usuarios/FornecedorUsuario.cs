using System.ComponentModel.DataAnnotations;
using B2B_Supply_API.Models.Fornecedores;

namespace B2B_Supply_API.Models.Usuarios;

public class FornecedorUsuario : Usuario
{
    [Required]
    public Guid FornecedorId { get; set; }

    public Fornecedor? Fornecedor { get; set; }
}
