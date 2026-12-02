using System.ComponentModel.DataAnnotations;

namespace B2B_Supply_API.Models.Auditoria;

public class LogIntegracaoExterna
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [StringLength(60)]
    public string Provedor { get; set; } = "BrasilAPI";

    [Required]
    [StringLength(80)]
    public string ChaveConsulta { get; set; } = string.Empty;

    public bool Sucesso { get; set; }

    public int? CodigoStatusHttp { get; set; }

    [StringLength(500)]
    public string? MensagemErro { get; set; }

    [StringLength(2000)]
    public string? PayloadResumo { get; set; }

    public DateTime ConsultadoEm { get; set; } = DateTime.UtcNow;
}
