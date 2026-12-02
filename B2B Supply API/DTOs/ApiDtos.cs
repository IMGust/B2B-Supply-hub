using System.ComponentModel.DataAnnotations;

namespace B2B_Supply_API.DTOs;

public record LoginRequestDto(
    [Required, EmailAddress] string Email,
    [Required] string Senha);

public record LoginResponseDto(
    Guid UsuarioId,
    string Nome,
    string Email,
    string Perfil,
    decimal? LimiteAlcada,
    Guid? FornecedorId,
    string Token,
    DateTime ExpiraEm);

public record CriarFornecedorDto(
    [Required, StringLength(18, MinimumLength = 14)] string Cnpj,
    [Required, StringLength(200)] string RazaoSocial,
    [StringLength(200)] string? NomeFantasia,
    [Required, StringLength(9)] string Cep,
    [Required, StringLength(200)] string Logradouro,
    [Required, StringLength(20)] string Numero,
    [StringLength(100)] string? Complemento,
    [Required, StringLength(100)] string Bairro,
    [Required, StringLength(120)] string MunicipioNome,
    [Required, StringLength(2, MinimumLength = 2)] string Uf,
    [StringLength(10)] string? CodigoIbge);

public record AtualizarFornecedorDto(
    [Required, StringLength(200)] string RazaoSocial,
    [StringLength(200)] string? NomeFantasia,
    [Required, StringLength(9)] string Cep,
    [Required, StringLength(200)] string Logradouro,
    [Required, StringLength(20)] string Numero,
    [StringLength(100)] string? Complemento,
    [Required, StringLength(100)] string Bairro,
    [Required, StringLength(120)] string MunicipioNome,
    [Required, StringLength(2, MinimumLength = 2)] string Uf,
    [StringLength(10)] string? CodigoIbge);

public record QualificarFornecedorDto(
    [Range(0, 100)] int Pontuacao,
    [StringLength(500)] string? Observacoes,
    [Required, StringLength(80)] string TipoDocumento,
    [Required, StringLength(80)] string NumeroDocumento,
    DateTime? ValidoAte,
    bool NormalizarViaBrasilApi = true);

public record CriarItemCatalogoDto(
    [Required] Guid FornecedorId,
    [Required] Guid CategoriaItemId,
    [Required, StringLength(50)] string Sku,
    [Required, StringLength(160)] string Nome,
    [Required, StringLength(20)] string UnidadeMedida,
    [Range(0.01, double.MaxValue)] decimal PrecoUnitario,
    List<Guid>? TagIds);

public record AtualizarItemCatalogoDto(
    [Required] Guid CategoriaItemId,
    [Required, StringLength(160)] string Nome,
    [Required, StringLength(20)] string UnidadeMedida,
    [Range(0.01, double.MaxValue)] decimal PrecoUnitario,
    bool Ativo);

public record ItemPedidoRequestDto(
    [Required] Guid ItemCatalogoId,
    [Range(0.01, double.MaxValue)] decimal Quantidade);

public record CriarPedidoDto(
    [Required] Guid FornecedorId,
    [Required] Guid CondicaoPagamentoId,
    [Required, MinLength(1)] List<ItemPedidoRequestDto> Itens);

public record DecisaoAprovacaoDto(
    [StringLength(400)] string? Justificativa);

public record RejeitarPedidoDto(
    [Required, StringLength(400)] string Motivo,
    bool DevolverParaAjuste = false);
