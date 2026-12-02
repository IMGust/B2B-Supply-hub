using System.Security.Claims;
using System.Text.RegularExpressions;
using B2B_Supply_API.Data;
using B2B_Supply_API.DTOs;
using B2B_Supply_API.Models.Fornecedores;
using B2B_Supply_API.Models.Localizacao;
using B2B_Supply_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace B2B_Supply_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FornecedoresController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IBrasilApiService _brasilApi;

    public FornecedoresController(AppDbContext db, IBrasilApiService brasilApi)
    {
        _db = db;
        _brasilApi = brasilApi;
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var fornecedores = await _db.Fornecedores
            .Include(f => f.Endereco)
                .ThenInclude(e => e!.Municipio)
            .Include(f => f.FichaQualificacao)
                .ThenInclude(fq => fq!.Documentos)
            .OrderBy(f => f.RazaoSocial)
            .Select(f => new
            {
                f.Id,
                f.Cnpj,
                f.RazaoSocial,
                f.NomeFantasia,
                StatusQualificacao = f.StatusQualificacao.ToString(),
                f.QualificadoEm,
                Endereco = f.Endereco == null ? null : new
                {
                    f.Endereco.Id,
                    f.Endereco.Cep,
                    f.Endereco.Logradouro,
                    f.Endereco.Numero,
                    f.Endereco.Complemento,
                    f.Endereco.Bairro,
                    Municipio = f.Endereco.Municipio == null ? null : new
                    {
                        f.Endereco.Municipio.Id,
                        f.Endereco.Municipio.CodigoIbge,
                        f.Endereco.Municipio.Nome,
                        f.Endereco.Municipio.Uf
                    }
                },
                FichaQualificacao = f.FichaQualificacao == null ? null : new
                {
                    f.FichaQualificacao.Id,
                    f.FichaQualificacao.Pontuacao,
                    f.FichaQualificacao.Observacoes,
                    f.FichaQualificacao.DataAvaliacao,
                    Documentos = f.FichaQualificacao.Documentos.Select(d => new
                    {
                        d.Id,
                        d.TipoDocumento,
                        d.NumeroDocumento,
                        d.ValidoAte
                    }).ToList()
                }
            })
            .ToListAsync();

        return Ok(fornecedores);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var f = await _db.Fornecedores
            .Include(x => x.Endereco)
                .ThenInclude(e => e!.Municipio)
            .Include(x => x.FichaQualificacao)
                .ThenInclude(fq => fq!.Documentos)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (f is null)
            return NotFound(new { mensagem = "Fornecedor não encontrado." });

        return Ok(new
        {
            f.Id,
            f.Cnpj,
            f.RazaoSocial,
            f.NomeFantasia,
            StatusQualificacao = f.StatusQualificacao.ToString(),
            f.QualificadoEm,
            Endereco = f.Endereco == null ? null : new
            {
                f.Endereco.Cep,
                f.Endereco.Logradouro,
                f.Endereco.Numero,
                f.Endereco.Complemento,
                f.Endereco.Bairro,
                MunicipioNome = f.Endereco.Municipio?.Nome,
                Uf = f.Endereco.Municipio?.Uf,
                CodigoIbge = f.Endereco.Municipio?.CodigoIbge
            },
            FichaQualificacao = f.FichaQualificacao == null ? null : new
            {
                f.FichaQualificacao.Pontuacao,
                f.FichaQualificacao.Observacoes,
                f.FichaQualificacao.DataAvaliacao,
                Documentos = f.FichaQualificacao.Documentos.Select(d => new
                {
                    d.Id,
                    d.TipoDocumento,
                    d.NumeroDocumento,
                    d.ValidoAte
                })
            }
        });
    }

    [HttpPost]
    [Authorize(Roles = "Comprador,Administrador")]
    public async Task<IActionResult> Criar([FromBody] CriarFornecedorDto dto)
    {
        var cnpjLimpo = Regex.Replace(dto.Cnpj, @"\D", "");
        if (cnpjLimpo.Length != 14)
            return BadRequest(new { mensagem = "CNPJ deve conter 14 dígitos numéricos." });

        if (await _db.Fornecedores.AnyAsync(f => f.Cnpj == cnpjLimpo))
            return Conflict(new { mensagem = "Já existe um fornecedor cadastrado com este CNPJ." });

        var municipio = await ObterOuCriarMunicipioAsync(dto.MunicipioNome, dto.Uf, dto.CodigoIbge);

        var endereco = new Endereco
        {
            Cep = Regex.Replace(dto.Cep, @"\D", ""),
            Logradouro = dto.Logradouro.Trim(),
            Numero = dto.Numero.Trim(),
            Complemento = dto.Complemento?.Trim(),
            Bairro = dto.Bairro.Trim(),
            MunicipioId = municipio.Id,
            Municipio = municipio
        };
        _db.Enderecos.Add(endereco);

        var fornecedor = new Fornecedor
        {
            Cnpj = cnpjLimpo,
            RazaoSocial = dto.RazaoSocial.Trim(),
            NomeFantasia = dto.NomeFantasia?.Trim(),
            EnderecoId = endereco.Id,
            Endereco = endereco
        };
        _db.Fornecedores.Add(fornecedor);

        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(ObterPorId), new { id = fornecedor.Id }, new
        {
            fornecedor.Id,
            fornecedor.Cnpj,
            fornecedor.RazaoSocial,
            StatusQualificacao = fornecedor.StatusQualificacao.ToString(),
            Municipio = $"{municipio.Nome}/{municipio.Uf}"
        });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Comprador,Administrador")]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarFornecedorDto dto)
    {
        var fornecedor = await _db.Fornecedores
            .Include(f => f.Endereco)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (fornecedor is null)
            return NotFound(new { mensagem = "Fornecedor não encontrado." });

        var municipio = await ObterOuCriarMunicipioAsync(dto.MunicipioNome, dto.Uf, dto.CodigoIbge);

        fornecedor.RazaoSocial = dto.RazaoSocial.Trim();
        fornecedor.NomeFantasia = dto.NomeFantasia?.Trim();

        if (fornecedor.Endereco is not null)
        {
            fornecedor.Endereco.Cep = Regex.Replace(dto.Cep, @"\D", "");
            fornecedor.Endereco.Logradouro = dto.Logradouro.Trim();
            fornecedor.Endereco.Numero = dto.Numero.Trim();
            fornecedor.Endereco.Complemento = dto.Complemento?.Trim();
            fornecedor.Endereco.Bairro = dto.Bairro.Trim();
            fornecedor.AtualizarMunicipioNormalizado(municipio);
        }

        await _db.SaveChangesAsync();
        return Ok(new { mensagem = "Fornecedor atualizado com sucesso.", fornecedor.Id });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Comprador,Administrador")]
    public async Task<IActionResult> Excluir(Guid id)
    {
        var fornecedor = await _db.Fornecedores
            .Include(f => f.Pedidos)
            .Include(f => f.ItensCatalogo)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (fornecedor is null)
            return NotFound(new { mensagem = "Fornecedor não encontrado." });

        if (fornecedor.Pedidos.Count > 0 || fornecedor.ItensCatalogo.Count > 0)
            return Conflict(new { mensagem = "Não é possível excluir fornecedor com pedidos ou itens de catálogo vinculados." });

        _db.Fornecedores.Remove(fornecedor);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:guid}/qualificar")]
    [Authorize(Roles = "Comprador,Administrador")]
    public async Task<IActionResult> Qualificar(Guid id, [FromBody] QualificarFornecedorDto dto, CancellationToken ct)
    {
        var fornecedor = await _db.Fornecedores
            .Include(f => f.Endereco)
                .ThenInclude(e => e!.Municipio)
            .Include(f => f.FichaQualificacao)
                .ThenInclude(fq => fq!.Documentos)
            .FirstOrDefaultAsync(f => f.Id == id, ct);

        if (fornecedor is null)
            return NotFound(new { mensagem = "Fornecedor não encontrado." });

        string? avisoIntegracao = null;
        if (dto.NormalizarViaBrasilApi && fornecedor.Endereco is not null)
        {
            var cepResp = await _brasilApi.ConsultarCepAsync(fornecedor.Endereco.Cep, ct);
            if (cepResp.Sucesso && cepResp.Dados is not null &&
                !string.IsNullOrWhiteSpace(cepResp.Dados.City) &&
                !string.IsNullOrWhiteSpace(cepResp.Dados.State))
            {
                var municipioNormalizado = await ObterOuCriarMunicipioAsync(
                    cepResp.Dados.City,
                    cepResp.Dados.State,
                    null);
                fornecedor.AtualizarMunicipioNormalizado(municipioNormalizado);
            }
            else
            {
                avisoIntegracao = $"Normalização externa não aplicada ({cepResp.Mensagem}); mantido município atual.";
            }
        }

        if (fornecedor.FichaQualificacao is null)
        {
            fornecedor.FichaQualificacao = new FichaQualificacao
            {
                FornecedorId = fornecedor.Id,
                Pontuacao = dto.Pontuacao,
                Observacoes = dto.Observacoes,
                DataAvaliacao = DateTime.UtcNow
            };
            _db.FichasQualificacao.Add(fornecedor.FichaQualificacao);
        }
        else
        {
            fornecedor.FichaQualificacao.Pontuacao = dto.Pontuacao;
            fornecedor.FichaQualificacao.Observacoes = dto.Observacoes;
            fornecedor.FichaQualificacao.DataAvaliacao = DateTime.UtcNow;
        }

        var doc = new DocumentoQualificacao
        {
            FichaQualificacaoId = fornecedor.FichaQualificacao.Id,
            TipoDocumento = dto.TipoDocumento.Trim(),
            NumeroDocumento = dto.NumeroDocumento.Trim(),
            ValidoAte = dto.ValidoAte ?? DateTime.UtcNow.AddDays(180)
        };
        fornecedor.FichaQualificacao.Documentos.Add(doc);
        _db.DocumentosQualificacao.Add(doc);

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userId = Guid.TryParse(userIdStr, out var parsed) ? parsed : Guid.Empty;

        try
        {
            fornecedor.Qualificar(userId);
        }
        catch (InvalidOperationException ex)
        {
            fornecedor.RejeitarQualificacao();
            await _db.SaveChangesAsync(ct);
            return UnprocessableEntity(new
            {
                mensagem = ex.Message,
                statusQualificacao = fornecedor.StatusQualificacao.ToString(),
                avisoIntegracao
            });
        }

        await _db.SaveChangesAsync(ct);

        return Ok(new
        {
            fornecedor.Id,
            fornecedor.RazaoSocial,
            StatusQualificacao = fornecedor.StatusQualificacao.ToString(),
            Pontuacao = fornecedor.FichaQualificacao.Pontuacao,
            MunicipioNormalizado = fornecedor.Endereco?.Municipio is not null
                ? $"{fornecedor.Endereco.Municipio.Nome}/{fornecedor.Endereco.Municipio.Uf}"
                : null,
            avisoIntegracao
        });
    }

    private async Task<Municipio> ObterOuCriarMunicipioAsync(string nome, string uf, string? codigoIbge)
    {
        var nomeNorm = nome.Trim();
        var ufNorm = uf.Trim().ToUpperInvariant();

        if (!string.IsNullOrWhiteSpace(codigoIbge))
        {
            var porIbge = await _db.Municipios.FirstOrDefaultAsync(m => m.CodigoIbge == codigoIbge.Trim());
            if (porIbge is not null)
                return porIbge;
        }

        var porNomeUf = await _db.Municipios
            .FirstOrDefaultAsync(m => m.Nome == nomeNorm && m.Uf == ufNorm);

        if (porNomeUf is not null)
            return porNomeUf;

        var ibge = !string.IsNullOrWhiteSpace(codigoIbge)
            ? codigoIbge.Trim()
            : $"LOC-{Math.Abs((nomeNorm + ufNorm).GetHashCode()) % 9999999:D7}";

        var novo = new Municipio
        {
            CodigoIbge = ibge,
            Nome = nomeNorm,
            Uf = ufNorm
        };
        _db.Municipios.Add(novo);
        return novo;
    }
}
