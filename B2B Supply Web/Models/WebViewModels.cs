using System.ComponentModel.DataAnnotations;

namespace B2B_Supply_Web.Models;

public class PerfilDemoVm
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Perfil { get; set; } = string.Empty;
    public decimal? LimiteAlcada { get; set; }
}

public class LoginFormVm
{
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    [DataType(DataType.Password)]
    public string Senha { get; set; } = string.Empty;
}

public class LoginResponseVm
{
    public Guid UsuarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Perfil { get; set; } = string.Empty;
    public decimal? LimiteAlcada { get; set; }
    public Guid? FornecedorId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiraEm { get; set; }
}

public class CatalogoPublicoItemVm
{
    public Guid Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string UnidadeMedida { get; set; } = string.Empty;
    public decimal PrecoUnitario { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public Guid FornecedorId { get; set; }
    public string Fornecedor { get; set; } = string.Empty;
    public string? Municipio { get; set; }
    public List<string> Tags { get; set; } = new();
}

public class FornecedorPublicoVm
{
    public Guid Id { get; set; }
    public string Cnpj { get; set; } = string.Empty;
    public string RazaoSocial { get; set; } = string.Empty;
    public string? NomeFantasia { get; set; }
    public string StatusQualificacao { get; set; } = string.Empty;
    public int? Pontuacao { get; set; }
    public string? Municipio { get; set; }
    public string? Uf { get; set; }
}

public class HomeIndexVm
{
    public string? Busca { get; set; }
    public List<CatalogoPublicoItemVm> Catalogo { get; set; } = new();
    public List<FornecedorPublicoVm> FornecedoresQualificados { get; set; } = new();
    public List<PerfilDemoVm> PerfisDemo { get; set; } = new();
}

public class MunicipioVm
{
    public Guid Id { get; set; }
    public string CodigoIbge { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Uf { get; set; } = string.Empty;
}

public class EnderecoVm
{
    public Guid Id { get; set; }
    public string Cep { get; set; } = string.Empty;
    public string Logradouro { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string? Complemento { get; set; }
    public string Bairro { get; set; } = string.Empty;
    public MunicipioVm? Municipio { get; set; }
}

public class FichaQualificacaoVm
{
    public Guid Id { get; set; }
    public int Pontuacao { get; set; }
    public string? Observacoes { get; set; }
    public DateTime DataAvaliacao { get; set; }
}

public class FornecedorDetalheVm
{
    public Guid Id { get; set; }
    public string Cnpj { get; set; } = string.Empty;
    public string RazaoSocial { get; set; } = string.Empty;
    public string? NomeFantasia { get; set; }
    public string StatusQualificacao { get; set; } = string.Empty;
    public DateTime? QualificadoEm { get; set; }
    public EnderecoVm? Endereco { get; set; }
    public FichaQualificacaoVm? FichaQualificacao { get; set; }
}

public class CriarFornecedorVm
{
    [Required(ErrorMessage = "CNPJ é obrigatório.")]
    public string Cnpj { get; set; } = string.Empty;
    [Required(ErrorMessage = "Razão Social é obrigatória.")]
    public string RazaoSocial { get; set; } = string.Empty;
    public string? NomeFantasia { get; set; }
    [Required(ErrorMessage = "CEP é obrigatório.")]
    public string Cep { get; set; } = string.Empty;
    [Required(ErrorMessage = "Logradouro é obrigatório.")]
    public string Logradouro { get; set; } = string.Empty;
    [Required(ErrorMessage = "Número é obrigatório.")]
    public string Numero { get; set; } = string.Empty;
    public string? Complemento { get; set; }
    [Required(ErrorMessage = "Bairro é obrigatório.")]
    public string Bairro { get; set; } = string.Empty;
    [Required(ErrorMessage = "Município é obrigatório.")]
    public string MunicipioNome { get; set; } = string.Empty;
    [Required(ErrorMessage = "UF é obrigatória.")]
    [StringLength(2, MinimumLength = 2)]
    public string Uf { get; set; } = string.Empty;
    public string? CodigoIbge { get; set; }
}

public class CondicaoPagamentoVm
{
    public Guid Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public int QuantidadeParcelas { get; set; }
    public int PrazoDiasPrimeiraParcela { get; set; }
}

public class CategoriaItemVm
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
}

public class TagItemVm
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
}

public class ParametrosVm
{
    public List<CategoriaItemVm> Categorias { get; set; } = new();
    public List<TagItemVm> Tags { get; set; } = new();
    public List<CondicaoPagamentoVm> CondicoesPagamento { get; set; } = new();
}

public class ItemCatalogoAdminVm
{
    public Guid Id { get; set; }
    public Guid FornecedorId { get; set; }
    public string Fornecedor { get; set; } = string.Empty;
    public string FornecedorStatus { get; set; } = string.Empty;
    public Guid CategoriaItemId { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string UnidadeMedida { get; set; } = string.Empty;
    public decimal PrecoUnitario { get; set; }
    public bool Ativo { get; set; }
}

public class CriarItemCatalogoVm
{
    [Required(ErrorMessage = "Selecione o fornecedor.")]
    public Guid FornecedorId { get; set; }
    [Required(ErrorMessage = "Selecione a categoria.")]
    public Guid CategoriaItemId { get; set; }
    [Required(ErrorMessage = "O SKU é obrigatório.")]
    public string Sku { get; set; } = string.Empty;
    [Required(ErrorMessage = "O nome do produto é obrigatório.")]
    public string Nome { get; set; } = string.Empty;
    [Required(ErrorMessage = "A unidade de medida é obrigatória.")]
    public string UnidadeMedida { get; set; } = "UN";
    [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
    public decimal PrecoUnitario { get; set; }
    public List<Guid> TagIds { get; set; } = new();
}

public class PedidoResumoVm
{
    public Guid Id { get; set; }
    public string NumeroPedido { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal ValorTotal { get; set; }
    public DateTime CriadoEm { get; set; }
    public Guid FornecedorId { get; set; }
    public string Fornecedor { get; set; } = string.Empty;
    public string Comprador { get; set; } = string.Empty;
    public string CondicaoPagamento { get; set; } = string.Empty;
    public int QuantidadeItens { get; set; }
    public Guid? CompromissoFinanceiroId { get; set; }
}

public class PedidoDetalheVm
{
    public Guid Id { get; set; }
    public string NumeroPedido { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal ValorTotal { get; set; }
    public DateTime CriadoEm { get; set; }
    public FornecedorRefVm? Fornecedor { get; set; }
    public CompradorRefVm? Comprador { get; set; }
    public CondicaoPagamentoVm? CondicaoPagamento { get; set; }
    public List<ItemPedidoVm> Itens { get; set; } = new();
    public List<HistoricoStatusVm> HistoricoStatus { get; set; } = new();
    public AprovacaoVm? Aprovacao { get; set; }
    public CompromissoResumoVm? CompromissoFinanceiro { get; set; }
}

public class FornecedorRefVm { public Guid FornecedorId { get; set; } public string RazaoSocial { get; set; } = string.Empty; public string Cnpj { get; set; } = string.Empty; }
public class CompradorRefVm { public Guid CompradorId { get; set; } public string Nome { get; set; } = string.Empty; public string Departamento { get; set; } = string.Empty; }
public class ItemPedidoVm { public string Sku { get; set; } = string.Empty; public string NomeItem { get; set; } = string.Empty; public decimal Quantidade { get; set; } public decimal PrecoUnitarioSnapshot { get; set; } public decimal Subtotal { get; set; } }
public class HistoricoStatusVm { public string StatusAnterior { get; set; } = string.Empty; public string StatusNovo { get; set; } = string.Empty; public string? Observacao { get; set; } public DateTime RegistradoEm { get; set; } }
public class AprovacaoVm { public bool Aprovado { get; set; } public string? Aprovador { get; set; } public string? Justificativa { get; set; } public DateTime DataDecisao { get; set; } }

public class ParcelaVm
{
    public int NumeroParcela { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataVencimento { get; set; }
    public bool Paga { get; set; }
}

public class CompromissoResumoVm
{
    public Guid Id { get; set; }
    public decimal ValorTotal { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime GeradoEm { get; set; }
    public List<ParcelaVm> Parcelas { get; set; } = new();
}

public class CompromissoFinanceiroVm
{
    public Guid Id { get; set; }
    public Guid PedidoId { get; set; }
    public string NumeroPedido { get; set; } = string.Empty;
    public string Fornecedor { get; set; } = string.Empty;
    public string FornecedorCnpj { get; set; } = string.Empty;
    public decimal ValorTotal { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime GeradoEm { get; set; }
    public List<ParcelaVm> Parcelas { get; set; } = new();
}

public class LogIntegracaoVm
{
    public Guid Id { get; set; }
    public string Provedor { get; set; } = string.Empty;
    public string ChaveConsulta { get; set; } = string.Empty;
    public bool Sucesso { get; set; }
    public int? CodigoStatusHttp { get; set; }
    public string? MensagemErro { get; set; }
    public string? PayloadResumo { get; set; }
    public DateTime ConsultadoEm { get; set; }
}

public class CriarPedidoFormVm
{
    [Required]
    public Guid FornecedorId { get; set; }
    [Required]
    public Guid CondicaoPagamentoId { get; set; }
    [Required]
    public Guid ItemCatalogoId { get; set; }
    [Range(1, 10000)]
    public decimal Quantidade { get; set; } = 1;
}
