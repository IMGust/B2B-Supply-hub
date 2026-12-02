using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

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

    [Required]
    [StringLength(500)]
    public string SenhaHash { get; private set; } = string.Empty;

    public bool Ativo { get; private set; } = true;

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public void DefinirSenha(string senhaTextoPlano)
    {
        if (string.IsNullOrWhiteSpace(senhaTextoPlano) || senhaTextoPlano.Length < 6)
            throw new ArgumentException("A senha deve possuir ao menos 6 caracteres.", nameof(senhaTextoPlano));

        var hasher = new PasswordHasher<Usuario>();
        SenhaHash = hasher.HashPassword(this, senhaTextoPlano);
    }

    public bool ValidarSenha(string senhaTextoPlano)
    {
        if (string.IsNullOrWhiteSpace(SenhaHash) || string.IsNullOrWhiteSpace(senhaTextoPlano))
            return false;

        var hasher = new PasswordHasher<Usuario>();
        var result = hasher.VerifyHashedPassword(this, SenhaHash, senhaTextoPlano);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }

    public void AlterarStatus(bool ativo)
    {
        Ativo = ativo;
    }
}
