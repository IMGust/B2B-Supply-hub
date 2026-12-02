using System.ComponentModel.DataAnnotations;

namespace B2B_Supply_API.Models.Fornecedores;

public class DocumentoQualificacao
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid FichaQualificacaoId { get; set; }

    public FichaQualificacao? FichaQualificacao { get; set; }

    [Required(ErrorMessage = "O tipo do documento é obrigatório.")]
    [StringLength(80)]
    public string TipoDocumento { get; set; } = string.Empty;

    [Required(ErrorMessage = "O número do documento é obrigatório.")]
    [StringLength(80)]
    public string NumeroDocumento { get; set; } = string.Empty;

    public DateTime? ValidoAte { get; set; }

    public bool EstaValido(DateTime dataReferencia)
    {
        return !ValidoAte.HasValue || ValidoAte.Value.Date >= dataReferencia.Date;
    }
}
