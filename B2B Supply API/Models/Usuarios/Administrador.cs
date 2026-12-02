using System.ComponentModel.DataAnnotations;

namespace B2B_Supply_API.Models.Usuarios;

public class Administrador : Usuario
{
    [Required(ErrorMessage = "O nível de acesso é obrigatório.")]
    [StringLength(60)]
    public string NivelAcesso { get; set; } = "Full";
}
