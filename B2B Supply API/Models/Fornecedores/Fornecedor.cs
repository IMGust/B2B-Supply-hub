using System.ComponentModel.DataAnnotations;
using B2B_Supply_API.Models.Catalogo;
using B2B_Supply_API.Models.Enums;
using B2B_Supply_API.Models.Financeiro;
using B2B_Supply_API.Models.Localizacao;
using B2B_Supply_API.Models.Pedidos;
using B2B_Supply_API.Models.Usuarios;

namespace B2B_Supply_API.Models.Fornecedores;

public class Fornecedor
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "O CNPJ é obrigatório.")]
    [StringLength(18, MinimumLength = 14)]
    public string Cnpj { get; set; } = string.Empty;

    [Required(ErrorMessage = "A razão social é obrigatória.")]
    [StringLength(200)]
    public string RazaoSocial { get; set; } = string.Empty;

    [StringLength(200)]
    public string? NomeFantasia { get; set; }

    public StatusQualificacao StatusQualificacao { get; private set; } = StatusQualificacao.Pendente;

    [Required]
    public Guid EnderecoId { get; set; }

    public Endereco? Endereco { get; set; }

    public FichaQualificacao? FichaQualificacao { get; set; }

    public Guid? QualificadoPorId { get; private set; }
    public DateTime? QualificadoEm { get; private set; }

    public ICollection<FornecedorUsuario> Usuarios { get; set; } = new List<FornecedorUsuario>();
    public ICollection<ItemCatalogo> ItensCatalogo { get; set; } = new List<ItemCatalogo>();
    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
    public ICollection<CompromissoFinanceiro> CompromissosFinanceiros { get; set; } = new List<CompromissoFinanceiro>();

    public void Qualificar(Guid aprovadoPorId)
    {
        if (FichaQualificacao is null || !FichaQualificacao.AptaParaQualificacao())
            throw new InvalidOperationException("O fornecedor não possui ficha apta para qualificação.");

        StatusQualificacao = StatusQualificacao.Qualificado;
        QualificadoPorId = aprovadoPorId;
        QualificadoEm = DateTime.UtcNow;
    }

    public void RejeitarQualificacao()
    {
        StatusQualificacao = StatusQualificacao.Rejeitado;
    }

    public void Suspender()
    {
        StatusQualificacao = StatusQualificacao.Suspenso;
    }

    public void AtualizarMunicipioNormalizado(Municipio municipio)
    {
        if (Endereco is null)
            throw new InvalidOperationException("O fornecedor não possui endereço cadastrado.");

        Endereco.MunicipioId = municipio.Id;
        Endereco.Municipio = municipio;
    }
}
