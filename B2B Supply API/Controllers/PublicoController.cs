using B2B_Supply_API.Data;
using B2B_Supply_API.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace B2B_Supply_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class PublicoController : ControllerBase
{
    private readonly AppDbContext _db;

    public PublicoController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("catalogo")]
    public async Task<IActionResult> ConsultarCatalogo([FromQuery] string? busca = null, [FromQuery] Guid? categoriaId = null)
    {
        var query = _db.ItensCatalogo
            .Include(i => i.Fornecedor)
                .ThenInclude(f => f!.Endereco)
                    .ThenInclude(e => e!.Municipio)
            .Include(i => i.CategoriaItem)
            .Include(i => i.Tags)
                .ThenInclude(it => it.TagItem)
            .Where(i => i.Ativo && i.Fornecedor != null && i.Fornecedor.StatusQualificacao == StatusQualificacao.Qualificado);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            query = query.Where(i => i.Nome.Contains(termo) || i.Sku.Contains(termo));
        }

        if (categoriaId.HasValue)
            query = query.Where(i => i.CategoriaItemId == categoriaId.Value);

        var itens = await query
            .OrderBy(i => i.Nome)
            .Select(i => new
            {
                i.Id,
                i.Sku,
                i.Nome,
                i.UnidadeMedida,
                i.PrecoUnitario,
                Categoria = i.CategoriaItem!.Nome,
                FornecedorId = i.FornecedorId,
                Fornecedor = i.Fornecedor!.RazaoSocial,
                Municipio = i.Fornecedor.Endereco != null && i.Fornecedor.Endereco.Municipio != null
                    ? $"{i.Fornecedor.Endereco.Municipio.Nome}/{i.Fornecedor.Endereco.Municipio.Uf}"
                    : null,
                Tags = i.Tags.Select(t => t.TagItem!.Nome).ToList()
            })
            .ToListAsync();

        return Ok(itens);
    }

    [HttpGet("fornecedores")]
    public async Task<IActionResult> ConsultarFornecedoresQualificados()
    {
        var fornecedores = await _db.Fornecedores
            .Include(f => f.Endereco)
                .ThenInclude(e => e!.Municipio)
            .Include(f => f.FichaQualificacao)
            .Where(f => f.StatusQualificacao == StatusQualificacao.Qualificado)
            .OrderBy(f => f.RazaoSocial)
            .Select(f => new
            {
                f.Id,
                f.Cnpj,
                f.RazaoSocial,
                f.NomeFantasia,
                StatusQualificacao = f.StatusQualificacao.ToString(),
                Pontuacao = f.FichaQualificacao != null ? f.FichaQualificacao.Pontuacao : (int?)null,
                Municipio = f.Endereco != null && f.Endereco.Municipio != null
                    ? f.Endereco.Municipio.Nome
                    : null,
                Uf = f.Endereco != null && f.Endereco.Municipio != null
                    ? f.Endereco.Municipio.Uf
                    : null
            })
            .ToListAsync();

        return Ok(fornecedores);
    }

    [HttpGet("parametros")]
    public async Task<IActionResult> ConsultarParametros()
    {
        var categorias = await _db.CategoriasItem
            .Where(c => c.Ativa)
            .OrderBy(c => c.Nome)
            .Select(c => new { c.Id, c.Codigo, c.Nome })
            .ToListAsync();

        var tags = await _db.TagsItem
            .OrderBy(t => t.Nome)
            .Select(t => new { t.Id, t.Nome })
            .ToListAsync();

        var condicoes = await _db.CondicoesPagamento
            .OrderBy(cp => cp.QuantidadeParcelas)
            .Select(cp => new { cp.Id, cp.Descricao, cp.QuantidadeParcelas, cp.PrazoDiasPrimeiraParcela })
            .ToListAsync();

        return Ok(new
        {
            Categorias = categorias,
            Tags = tags,
            CondicoesPagamento = condicoes
        });
    }
}
