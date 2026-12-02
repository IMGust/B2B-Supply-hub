using System.ComponentModel.DataAnnotations;

namespace B2B_Supply_API.Models.Usuarios;

public abstract class Usuario
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "O nome do usuário é obrigatório.")]
    [StringLength(150, MinimumLength = 3)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Formato de e-mail inválido.")]
    [StringLength(180)]
    public string Email { get; set; } = string.Empty;

    public bool Ativo { get; private set; } = true;

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public void AlterarStatus(bool ativo)
    {
        Ativo = ativo;
    }
}
