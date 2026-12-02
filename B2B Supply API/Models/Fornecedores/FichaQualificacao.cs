using System.ComponentModel.DataAnnotations;

namespace B2B_Supply_API.Models.Fornecedores;

public class FichaQualificacao
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid FornecedorId { get; set; }

    public Fornecedor? Fornecedor { get; set; }

    [Range(0, 100, ErrorMessage = "A pontuação deve estar entre 0 e 100.")]
    public int Pontuacao { get; set; }

    [StringLength(500)]
    public string? Observacoes { get; set; }

    public DateTime DataAvaliacao { get; set; } = DateTime.UtcNow;

    public ICollection<DocumentoQualificacao> Documentos { get; set; } = new List<DocumentoQualificacao>();

    public bool AptaParaQualificacao()
    {
        var agora = DateTime.UtcNow;
        return Pontuacao >= 60
            && Documentos.Count > 0
            && Documentos.All(d => d.EstaValido(agora));
    }
}
